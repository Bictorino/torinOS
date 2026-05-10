# TorinOS — Arquitetura e Decisões Técnicas

---

## Estrutura de Projetos

A solução tem cinco assemblies. A regra é simples: as dependências só apontam para baixo, nunca para cima.

```
torinOS.Domain        → nenhuma dependência externa
torinOS.Infra         → depende de Domain
torinOS.Repositories  → depende de Domain + Infra
torinOS.Services      → depende de Domain + Infra + Repositories
torinOS.UI            → depende de Domain + Infra + Services
```

`Domain` é o núcleo — entidades, enums, exceções e as **interfaces** dos repositórios. Colocar as interfaces no `Domain` 
em vez de no `Repositories` é o que implementa o Dependency Inversion sem precisar de um container de DI: `Services` depende de `IClienteRepository`, 
não de `ClienteRepository`. Isso também significa que `Domain` compila sem Npgsql, sem Newtonsoft, sem nada além do runtime do .NET.

`Infra` tem três responsabilidades: criar conexões (`DbConnectionFactory`), manter o usuário logado na sessão (`SessionContext`) e gravar logs em arquivo (`Logger`).
 Propositalmente pequeno — infraestrutura transversal que qualquer camada pode usar sem criar ciclo de dependência.

---

## Domínio

### Hierarquia de ItemComercial

`Servico` e `Produto` herdam de `ItemComercial`, uma classe abstrata. A herança aqui não é forçada — ela existe porque os dois compartilham `Nome`, `ValorBase`, `PercentualImposto` e `Ativo`, 
e porque `ItemOrdemServico` precisa referenciar um ou outro sem duplicar campos de preço. `Produto` é um esqueleto por ora, mas a hierarquia já está estruturada para absorver lógica de estoque quando necessário.

### OrdemServico como agregado

`OrdemServico` concentra as regras que envolvem ela e seus itens:

- `PodeEditarItens` — retorna `false` se o status for `Concluida` ou `Cancelada`. Em vez de espalhar esse `if` pelos formulários, a verificação fica na entidade e a UI apenas consulta.
- `TransicoesValidas()` — retorna os status para os quais a OS pode avançar a partir do estado atual. O combo de status no formulário é construído dinamicamente com esse retorno.
 Se a máquina de estados mudar, só essa função muda.
- `RecalcularTotal()` — soma `ValorTotalItem` de todos os itens. Chamado pelo service antes de qualquer escrita.

### Snapshot de preço nos itens

Quando um item é adicionado a uma OS, `ValorUnitario` e `PercentualImpostoAplicado` são copiados do catálogo e gravados no `ItemOrdemServico`. 
A intenção é clara: o que importa para a OS é o preço acordado no momento da abertura, não o preço atual do serviço. Isso é integridade histórica — alterações futuras no catálogo não retroagem.

O cálculo do item:
```csharp
public void Calcular() {
    var subtotal = Quantidade * ValorUnitario;
    ValorTotalItem = subtotal + subtotal * (PercentualImpostoAplicado / 100m);
}
```

---

## Acesso a Dados

Optamos por ADO.NET puro porque o contexto pede controle explícito: queries com filtros dinâmicos, paginação com `COUNT(*)` separado, e o padrão de passar `conn + tx` para os repositórios de escrita.
 

### Leitura vs. escrita

Repositórios de leitura abrem a própria conexão:
```csharp
using (var conn = DbConnectionFactory.CreateConnection()) {
    await conn.OpenAsync();
    // SELECT ...
}
```

Repositórios de escrita recebem `conn` e `tx` como parâmetros. Quem manda a transação é o service — isso garante que uma operação de negócio (OS + itens + histórico) seja atômica,
 mesmo que envolva chamadas a múltiplos repositórios.

### WHERE dinâmico

Filtros combinados são construídos com `StringBuilder`:
```csharp
var where = new StringBuilder("WHERE 1=1");
var ps = new List<NpgsqlParameter>();

if (!string.IsNullOrWhiteSpace(nome)) {
    where.Append(" AND nome ILIKE @nome");
    ps.Add(new NpgsqlParameter("@nome", $"%{nome}%"));
}
```

Simples e sem magic. O `ILIKE` faz busca case-insensitive no PostgreSQL. Tudo parametrizado — sem interpolação de string em SQL.

### Ordinal caching

Para queries que retornam muitas linhas (listagens paginadas), o ordinal de cada coluna é resolvido uma vez antes do loop:
```csharp
private readonly struct OsOrd {
    public readonly int Id, ClienteId, Status;
    internal OsOrd(DbDataReader r) {
        Id       = r.GetOrdinal("id");
        ClienteId = r.GetOrdinal("cliente_id");
        Status   = r.GetOrdinal("status");
    }
}
// No loop: r.GetInt32(ord.Id)
```

`GetOrdinal` por nome a cada linha é O(n) sobre as colunas do reader. Por índice é O(1). Em listagens com milhares de linhas a diferença é mensurável.

---

## Transações e Integridade

Todo service de escrita segue o mesmo padrão:

```csharp
using (var conn = DbConnectionFactory.CreateConnection()) {
    await conn.OpenAsync();
    using (var tx = conn.BeginTransaction()) {
        try {
            await DbConnectionFactory.SetAuditUserAsync(conn, tx);
            await _repo.OperacaoAsync(entity, conn, tx);
            await _auditoria.RegistrarAsync(..., conn, tx);
            tx.Commit();
        } catch {
            tx.Rollback();
            throw;
        }
    }
}
```

`SetAuditUserAsync` precisa ser a primeira chamada da transação. Ele executa:
```sql
SELECT set_config('app.usuario', @login, true)
```

O `true` no terceiro parâmetro torna a configuração local para a transação corrente. 
Os triggers de auditoria no PostgreSQL leem essa configuração via `current_setting('app.usuario', true)` para saber quem fez a alteração. 
Se o `set_config` acontecer depois de um INSERT, o trigger desse INSERT já terá lido um valor vazio.

---

## Concorrência Otimista

A tabela `ordens_servico` tem a coluna `versao INTEGER NOT NULL DEFAULT 1`. Cada UPDATE incrementa essa coluna e inclui a versão conhecida pelo cliente na cláusula WHERE:

```sql
UPDATE ordens_servico
SET ..., versao = versao + 1
WHERE id = @id AND versao = @versaoAtual
```

Se outro usuário tiver salvo no intervalo, `versao` no banco já é maior que `@versaoAtual`, e o UPDATE não afeta nenhuma linha. O repositório verifica `ExecuteNonQueryAsync() == 0` e lança `ConcurrencyException`.

Por que a leitura da OS para validação ocorre **fora** da transação de escrita? Porque em concorrência otimista, bloquear a linha na leitura seria pessimismo — exatamente o que não queremos. 
A proteção real é o `WHERE versao = @versaoAtual` no UPDATE, que é atômico. 
Ler fora da transação e escrever com a versão verificada é o comportamento correto.

O fluxo com dois usuários simultâneos:
```
Usuário A: lê OS #10 com versao=3
Usuário B: lê OS #10 com versao=3

Usuário A salva → UPDATE WHERE versao=3 → afeta 1 linha → versao vira 4 → COMMIT
Usuário B salva → UPDATE WHERE versao=3 → afeta 0 linhas (versao=4 ≠ 3) → ConcurrencyException → ROLLBACK
UI do B exibe aviso e oferece recarregar
```

---

## Auditoria em Duas Camadas

Optamos por duas camadas complementares, cada uma cobrindo o que a outra não cobre.

**Triggers no PostgreSQL** (`fn_audit_trigger` em `database.sql`) disparam AFTER INSERT/UPDATE/DELETE em `ordens_servico` e `itens_ordem_servico`. Eles capturam `current_setting('app.usuario', true)` 
como identificador do usuário e gravam `row_to_json(OLD)` / `row_to_json(NEW)` na tabela `auditoria`. Qualquer alteração direta no banco — fora da aplicação — também é registrada.

**AuditoriaRepository** (aplicação C#) cobre as entidades sem trigger: clientes, serviços e usuários. Captura `SessionContext.NomeUsuario` e serializa um snapshot via `Newtonsoft.Json`. 
Como ocorre dentro da mesma transação, o registro de auditoria é atômico com a operação principal — se a OS não for salva, a auditoria também não vai.

Para consultar:
```sql
-- Histórico de uma OS
SELECT entidade, operacao, data_hora, usuario, snapshot_json
FROM auditoria
WHERE entidade = 'ordens_servico' AND id_registro = 42
ORDER BY data_hora;

-- Mudanças de status de uma OS
SELECT status_anterior, status_novo, data_hora, usuario
FROM historico_status_os
WHERE ordem_servico_id = 42
ORDER BY data_hora;
```

---

## Banco de Dados

### Schema resumido

| Tabela | Papel |
|---|---|
| `usuarios` | Contas de acesso; login único; soft-delete via `ativo` |
| `clientes` | Cadastro; documento único; tipo Física/Jurídica |
| `servicos` | Catálogo de serviços; `valor_base > 0`; imposto 0–100 |
| `produtos` | Catálogo de produtos (estrutura definida, sem lógica de negócio ainda) |
| `ordens_servico` | OS com status, `versao` para lock otimista |
| `itens_ordem_servico` | Itens com XOR entre `servico_id` e `produto_id` |
| `historico_status_os` | Log de cada mudança de status |
| `auditoria` | Snapshots JSON de todas as operações auditadas |

### Constraints relevantes

XOR nos itens — cada item pertence a exatamente um tipo de item comercial:
```sql
CONSTRAINT chk_item_tem_um_fk CHECK (
    (servico_id IS NOT NULL AND produto_id IS NULL)
    OR (produto_id IS NOT NULL AND servico_id IS NULL)
)
```

Banco como última linha de defesa:
```sql
CHECK (valor_base > 0)
CHECK (percentual_imposto >= 0 AND percentual_imposto <= 100)
CHECK (status IN ('Aberta', 'EmAndamento', 'Concluida', 'Cancelada'))
```

### Índices

O mais importante é o índice parcial nas OS ativas:
```sql
CREATE INDEX idx_os_ativas ON ordens_servico(data_abertura)
WHERE status NOT IN ('Concluida', 'Cancelada');
```

A esmagadora maioria das pesquisas do dia a dia filtra por OS abertas ou em andamento. 
Esse índice cobre exatamente esse subconjunto — quanto mais tempo o sistema estiver em uso e mais OS concluídas houver, mais impactante esse índice se torna.

Os demais índices são convencionais: `documento` em clientes (busca frequente e precisa ser único), `cliente_id` e `data_abertura` em `ordens_servico` (filtros principais da pesquisa), 
e um índice composto em `auditoria(entidade, id_registro)` para consultas de histórico.

---

## Tratamento de Erros

Validação em três camadas:

1. **UI / ErrorProvider** — campos obrigatórios e ranges numéricos, sem round-trip ao banco. Feedback visual imediato ao lado do campo problemático.

2. **Service / BusinessException** — regras que dependem de lógica de negócio: `ClienteId > 0`, não concluir OS com valor zero, transição de status inválida. A exceção carrega a mensagem que vai direto para o `MessageBox`.

3. **Banco / PostgresException** — última linha de defesa. SqlState `23505` é violação de UNIQUE (documento duplicado, login duplicado); `23503` é violação de FK (cliente com OS vinculada). 
A UI mapeia esses códigos para mensagens amigáveis.

```csharp
try { await service.SalvarAsync(entidade); }
catch (BusinessException ex)    { MessageBox.Show(ex.Message, "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Information); }
catch (ConcurrencyException)    { MessageBox.Show("Registro alterado por outro usuário. Recarregue e tente novamente.", "Conflito", MessageBoxButtons.OK, MessageBoxIcon.Warning); }
catch (PostgresException ex) when (ex.SqlState == "23505") { MessageBox.Show("Já existe um registro com esse dado.", "Aviso", ...); }
catch (PostgresException ex) when (ex.SqlState == "23503") { MessageBox.Show("Registro vinculado a outros dados.", "Aviso", ...); }
catch (Exception ex)            { Logger.Error(ex); MessageBox.Show("Erro inesperado. Consulte o log.", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error); }
```

`Logger.Error` grava o stack trace completo em arquivo — o `MessageBox` nunca expõe detalhes técnicos ao usuário.

---

## Sessão e Segurança

`SessionContext` é uma classe estática que guarda o usuário logado:

```csharp
public static class SessionContext {
    public static Usuario UsuarioAtual { get; private set; }
    public static string  NomeUsuario  => UsuarioAtual?.Login ?? "sistema";
    public static bool    IsLoggedIn   => UsuarioAtual != null;
    public static void Login(Usuario u)  { UsuarioAtual = u; }
    public static void Logout()          { UsuarioAtual = null; }
}
```

Estado global em aplicação desktop faz sentido — há um único usuário por processo.

---

## Formulários

### Padrão CRUD (Clientes, Serviços, Usuários)

Formulário único com dois painéis: grade de pesquisa sempre visível e `pnlDetalhe` oculto por padrão. Clicar em *Novo* ou *Editar* torna o painel visível; salvar ou cancelar o esconde. 
Evita janelas modais para operações simples — a experiência é mais fluida e o estado da pesquisa é preservado.

### OS: formulários separados

A OS é complexa o suficiente para justificar dois formulários distintos. `FrmPesquisaOS` gerencia filtros e a grade de resultados; `FrmOrdemServicoDetalhe` abre como filho MDI ao dar duplo clique em uma OS. 
Carregar os itens apenas ao abrir o detalhe (e não na pesquisa) é uma decisão de performance — a grade de pesquisa pode ter centenas de OS, e carregar todos os itens de cada uma seria custoso.

### MDI com instância única por tipo

```csharp
private void AbrirFormulario<T>() where T : Form, new() {
    var form = Application.OpenForms.OfType<T>().FirstOrDefault();
    if (form != null) { form.BringToFront(); return; }
    var novoForm = new T() { MdiParent = this };
    novoForm.Show();
}
```

Chamar o menu de Clientes duas vezes traz o `FrmClientes` que já está aberto ao invés de criar uma segunda instância. A OS é a exceção — cada OS pode ter seu próprio `FrmOrdemServicoDetalhe` aberto simultaneamente.

### DataPropertyName e Display properties

As colunas do `DataGridView` são configuradas com `DataPropertyName` apontando para propriedades `*Display` nas entidades:

```csharp
// Na entidade
public string ValorTotalDisplay   => ValorTotal.ToString("C2");
public string DataAberturaDisplay => DataAbertura.ToString("dd/MM/yyyy");

// No Designer.cs
colValorTotal.DataPropertyName   = "ValorTotalDisplay";
colDataAbertura.DataPropertyName = "DataAberturaDisplay";
```

A formatação vive na entidade, não espalhada pelos formulários. Se o formato de moeda mudar, muda em um lugar.
