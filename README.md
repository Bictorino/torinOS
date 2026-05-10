# TorinOS — Sistema de Gestão de Ordens de Serviço

TorinOS é uma aplicação desktop para gerenciar ordens de serviço, clientes e o catálogo de serviços prestados. Desenvolvida em Windows Forms com .NET Framework 4.6.2 e PostgreSQL, sem ORM.

---

## Pré-requisitos

| Software | Versão mínima |
|---|---|
| .NET Framework | 4.6.2 |
| PostgreSQL | 13 |
| Visual Studio / Build Tools | 2019 |

---

## Instalação

### 1. Banco de dados

Crie um banco chamado `torinos` (ou o nome que preferir — ajuste o `App.config` depois).

**Via psql:**
```bash
psql -U postgres -c "CREATE DATABASE torinos;"
psql -U postgres -d torinos -f "torinOS.UI/Scripts/database.sql"
```

**Via pgAdmin:** abra a query tool no banco criado, cole o conteúdo de `torinOS.UI/Scripts/database.sql` e execute.

O script é idempotente: usa `IF NOT EXISTS` em todas as criações e pode ser reexecutado sem apagar dados.

Se quiser dados de exemplo para testar (clientes, serviços e ordens pré-cadastradas):
```bash
psql -U postgres -d torinos -f "torinOS.UI/Scripts/dados.sql"
```

### 2. String de conexão

Abra `torinOS.UI/App.config` e ajuste conforme seu ambiente:

```xml
<connectionStrings>
  <add name="TorinOS"
       connectionString="Host=localhost;Port=5432;Database=torinos;Username=postgres;Password=postgres"
       providerName="Npgsql" />
</connectionStrings>
```

Parâmetros mais comuns de ajustar: `Password` e `Database`. Se o PostgreSQL estiver em outra máquina, altere `Host` também.

### 3. Build e execução

```powershell
dotnet build "torinOS.UI/torinOS.UI.csproj" --configuration Release
.\torinOS.UI\bin\Release\net462\torinOS.exe
```

Para rodar em modo Debug (com logs mais detalhados):
```powershell
dotnet build "torinOS.UI/torinOS.UI.csproj" --configuration Debug
.\torinOS.UI\bin\Debug\net462\torinOS.exe
```

Logs diários são gravados em `bin/.../logs/torinOS-AAAA-MM-DD.log`.

---

## Primeiro Acesso

Na tela de login, entre com:

- **Login:** `admin`
- **Senha:** `admin`

Após entrar, cadastre os usuários da sua equipe em **Cadastros → Usuários** e considere inativar ou trocar a senha do `admin` padrão.

---

## Usando o Sistema

### Clientes

Acesse por **Cadastros → Clientes**.

**Cadastrar:** clique em *Novo*, preencha nome, documento (CPF ou CNPJ), tipo de pessoa, e-mail e telefone. O documento precisa ser único — o sistema impede duplicatas.

**Pesquisar:** use os campos no topo (nome, documento, situação) em qualquer combinação e clique em *Pesquisar*. Deixar todos os filtros vazios traz a lista completa.

**Ativar / Inativar:** selecione o cliente na grade e clique em *Ativar* ou *Inativar*. Clientes com ordens de serviço vinculadas não podem ser excluídos — são apenas inativados. 
A pesquisa tem filtro de situação para mostrar só os ativos, só os inativos ou todos.

---

### Serviços

Acesse por **Cadastros → Serviços**.

Serviços compõem o catálogo de itens que podem ser adicionados a uma ordem. Cada serviço tem um **valor base** e um **percentual de imposto**.

**Importante:** alterar o valor base de um serviço não afeta ordens já criadas. Os itens de uma ordem registram o preço no momento em que foram adicionados — isso é intencional para preservar o histórico financeiro.

---

### Ordens de Serviço

Acesse por **Ordens de Serviço → Pesquisar OS**.

#### Criar uma nova OS

Clique em *Nova OS*. Selecione o cliente, preencha a observação se necessário, e salve. A OS começa com status **Aberta** e valor zero — os itens são adicionados na tela de detalhe.

#### Adicionar itens

Com a OS aberta, use o painel *Novo Item* na parte inferior:
1. Selecione o serviço no combo
2. Informe a quantidade
3. O valor unitário e o imposto são preenchidos automaticamente com base no catálogo
4. Clique em *Adicionar*

O valor total da OS é atualizado a cada item incluído ou removido.

#### Fluxo de status

```
Aberta  →  Em Andamento  →  Concluída
   ↘              ↘
     Cancelada   Cancelada
```

Para avançar o status, selecione a opção desejada no combo de status e salve. O sistema só exibe as transições permitidas — não é possível, por exemplo, voltar de *Concluída* para *Em Andamento*.

**Regras importantes:**
- Não é possível adicionar ou remover itens em uma OS com status *Concluída* ou *Cancelada*
- Não é possível concluir uma OS com valor total igual a zero
- Toda mudança de status é registrada no histórico

#### Conflito de edição simultânea

Se dois usuários abrirem a mesma OS ao mesmo tempo, o segundo que tentar salvar vai receber um aviso de conflito. Nesse caso, recarregue a OS para ver a versão atual e faça suas alterações novamente.
 Isso garante que nenhuma edição sobrescreva outra sem aviso.

---

### Relatórios

Acesse por **Relatórios → Relatório de OS**.

Filtre por **período** (data de abertura), **cliente** e **status**. Qualquer filtro pode ser deixado em branco para não restringir.

O relatório exibe as ordens agrupadas por cliente, com subtotal por cliente, total geral, total de impostos e quantidade de OS no período.

Para exportar em PDF: no visualizador do relatório, clique no ícone de exportação e escolha PDF.

---

### Usuários

Acesse por **Cadastros → Usuários**.

Apenas cadastre os usuários que precisam acessar o sistema. O campo *login* precisa ser único. Senhas são armazenadas com hash SHA-256 — o sistema nunca guarda a senha em texto puro.

Para inativar um usuário que saiu da equipe, selecione-o e clique em *Inativar*. Ele perde o acesso imediatamente no próximo login.

---

## Regras de Negócio

- Documento de cliente (CPF/CNPJ) deve ser único
- Valor base de serviço deve ser maior que zero
- Percentual de imposto deve estar entre 0% e 100%
- Não é possível excluir cliente com OS vinculada (inative-o)
- Itens de OS não podem ser editados se status for Concluída ou Cancelada
- Não é possível concluir OS com valor total igual a zero
- Alteração de preço no catálogo de serviços não retroage às OS já criadas

---

## Arquitetura

A solução é dividida em cinco projetos com dependências unidirecionais:

```
torinOS.UI  →  torinOS.Services  →  torinOS.Repositories
                                 →  torinOS.Infra
                                         ↓
                                  torinOS.Domain
```

`Domain` não tem dependência de nenhum outro projeto — contém apenas entidades, interfaces e exceções. As interfaces dos repositórios ficam no `Domain`, o que permite que `Services` dependa de contratos, não de implementações concretas.

Para mais detalhes sobre as decisões de design, consulte [ARQUITETURA_v2.md](ARQUITETURA_v2.md).

---

## Concorrência

O sistema usa **controle de concorrência otimista** via campo `versao` na tabela de ordens de serviço.

Quando um usuário abre uma OS, o sistema carrega a versão atual (ex: `versao = 3`). Ao salvar, o UPDATE inclui `WHERE id = @id AND versao = 3`. Se outro usuário tiver salvo a mesma OS nesse intervalo, a versão no banco já será 4, o UPDATE não afetará nenhuma linha, e o sistema detecta o conflito e exibe um aviso pedindo para recarregar.

O primeiro a salvar ganha. O segundo recebe um aviso claro e pode recarregar a OS para ver o que mudou antes de tentar novamente.

---

## Decisões Técnicas

**Sem ORM:** todo acesso ao banco usa `NpgsqlConnection` e `NpgsqlCommand` com parâmetros nomeados. Mais verboso, mas sem magic e com controle total sobre as queries executadas.

**Auditoria em duas camadas:** a aplicação grava na tabela `auditoria` após cada operação relevante (capturando o usuário logado e um snapshot JSON do estado). Além disso, triggers no PostgreSQL registram automaticamente qualquer alteração direta em `ordens_servico` e `itens_ordem_servico`, inclusive fora da aplicação.

**Soft-delete:** clientes, serviços e usuários são inativados em vez de excluídos fisicamente. Isso preserva a integridade referencial com as OS históricas.

**Paginação em todas as listagens:** queries usam `LIMIT`/`OFFSET` e retornam `PaginatedResult<T>` com total de registros. Itens de uma OS só são carregados ao abrir a OS — a grade de pesquisa não carrega itens.

**Snapshot de preço:** quando um item é adicionado a uma OS, o valor unitário e o percentual de imposto são copiados do catálogo e gravados no item. Futuras alterações no serviço não afetam OS existentes.

---

## Solução de Problemas

**Erro de build: "target framework not supported"**
Confirme que o .NET Framework 4.6.2 Developer Pack está instalado. Baixe em [microsoft.com/download](https://dotnet.microsoft.com/download/dotnet-framework/net462).
