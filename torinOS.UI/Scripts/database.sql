-- =====================================================================
-- TorinOS — Script de Banco de Dados Unificado
-- PostgreSQL 13+
--
-- Idempotente: pode ser executado várias vezes com segurança.
-- Funciona tanto para instalação nova quanto para atualização de
-- qualquer versão anterior.
--
-- Uso:
--   \i Scripts/database.sql
-- =====================================================================


-- =====================================================================
-- 1. TABELAS (schema final)
--    Em instalação nova, tudo é criado aqui.
--    Em banco existente, os CREATE TABLE IF NOT EXISTS são no-ops e as
--    alterações de schema são tratadas na seção 2 (migrações).
-- =====================================================================

CREATE TABLE IF NOT EXISTS usuarios (
    id          SERIAL       PRIMARY KEY,
    nome        VARCHAR(200) NOT NULL,
    login       VARCHAR(100) NOT NULL,
    senha_hash  VARCHAR(512) NOT NULL,
    is_admin    BOOLEAN      NOT NULL DEFAULT FALSE,
    ativo       BOOLEAN      NOT NULL DEFAULT TRUE,
    CONSTRAINT uq_usuarios_login UNIQUE (login)
);

CREATE TABLE IF NOT EXISTS clientes (
    id            SERIAL       PRIMARY KEY,
    nome          VARCHAR(200) NOT NULL,
    documento     VARCHAR(20)  NOT NULL,
    tipo          VARCHAR(10)  NOT NULL CHECK (tipo IN ('Fisica', 'Juridica')),
    email         VARCHAR(200),
    telefone      VARCHAR(20),
    data_cadastro TIMESTAMP    NOT NULL DEFAULT NOW(),
    ativo         BOOLEAN      NOT NULL DEFAULT TRUE,
    CONSTRAINT uq_clientes_documento UNIQUE (documento)
);

CREATE TABLE IF NOT EXISTS servicos (
    id                 SERIAL        PRIMARY KEY,
    nome               VARCHAR(200)  NOT NULL,
    descricao          TEXT,
    codigo_interno     VARCHAR(50),
    unidade_medida     VARCHAR(20)   NOT NULL DEFAULT 'hora',
    valor_base         NUMERIC(15,2) NOT NULL CHECK (valor_base > 0),
    percentual_imposto NUMERIC(5,2)  NOT NULL DEFAULT 0
                       CHECK (percentual_imposto >= 0 AND percentual_imposto <= 100),
    ativo              BOOLEAN       NOT NULL DEFAULT TRUE
);

CREATE TABLE IF NOT EXISTS produtos (
    id                 SERIAL        PRIMARY KEY,
    nome               VARCHAR(200)  NOT NULL,
    descricao          TEXT,
    codigo_interno     VARCHAR(50),
    unidade_medida     VARCHAR(20)   NOT NULL DEFAULT 'un',
    valor_base         NUMERIC(15,2) NOT NULL CHECK (valor_base > 0),
    percentual_imposto NUMERIC(5,2)  NOT NULL DEFAULT 0
                       CHECK (percentual_imposto >= 0 AND percentual_imposto <= 100),
    quantidade_estoque INTEGER       NOT NULL DEFAULT 0,
    ativo              BOOLEAN       NOT NULL DEFAULT TRUE
);

CREATE TABLE IF NOT EXISTS ordens_servico (
    id             SERIAL        PRIMARY KEY,
    cliente_id     INTEGER       NOT NULL REFERENCES clientes(id),
    data_abertura  TIMESTAMP     NOT NULL DEFAULT NOW(),
    data_conclusao TIMESTAMP,
    status         VARCHAR(20)   NOT NULL DEFAULT 'Aberta'
                   CHECK (status IN ('Aberta', 'EmAndamento', 'Concluida', 'Cancelada')),
    observacao     TEXT,
    valor_total    NUMERIC(15,2) NOT NULL DEFAULT 0 CHECK (valor_total >= 0),
    versao         INTEGER       NOT NULL DEFAULT 1
);

-- itens_ordem_servico: servico_id e produto_id são mutuamente exclusivos
-- (exatamente um deles deve estar preenchido — constraint chk_item_tem_um_fk)
CREATE TABLE IF NOT EXISTS itens_ordem_servico (
    id                          SERIAL        PRIMARY KEY,
    ordem_servico_id            INTEGER       NOT NULL REFERENCES ordens_servico(id) ON DELETE CASCADE,
    servico_id                  INTEGER       REFERENCES servicos(id),
    produto_id                  INTEGER       REFERENCES produtos(id),
    tipo_item                   VARCHAR(10)   NOT NULL DEFAULT 'Servico'
                                CHECK (tipo_item IN ('Servico', 'Produto')),
    item_nome                   VARCHAR(200)  NOT NULL,
    quantidade                  INTEGER       NOT NULL CHECK (quantidade > 0),
    valor_unitario              NUMERIC(15,2) NOT NULL CHECK (valor_unitario >= 0),
    percentual_imposto_aplicado NUMERIC(5,2)  NOT NULL DEFAULT 0
                                CHECK (percentual_imposto_aplicado >= 0
                                       AND percentual_imposto_aplicado <= 100),
    valor_total_item            NUMERIC(15,2) NOT NULL CHECK (valor_total_item >= 0),
    CONSTRAINT chk_item_tem_um_fk CHECK (
        (servico_id IS NOT NULL AND produto_id IS NULL)
        OR  (produto_id IS NOT NULL AND servico_id IS NULL)
    )
);

CREATE TABLE IF NOT EXISTS historico_status_os (
    id               SERIAL       PRIMARY KEY,
    ordem_servico_id INTEGER      NOT NULL REFERENCES ordens_servico(id),
    status_anterior  VARCHAR(20),
    status_novo      VARCHAR(20)  NOT NULL,
    data_hora        TIMESTAMP    NOT NULL DEFAULT NOW(),
    usuario          VARCHAR(200)
);

CREATE TABLE IF NOT EXISTS auditoria (
    id            SERIAL       PRIMARY KEY,
    entidade      VARCHAR(100) NOT NULL,
    id_registro   INTEGER      NOT NULL,
    operacao      VARCHAR(10)  NOT NULL CHECK (operacao IN ('INSERT', 'UPDATE', 'DELETE')),
    data_hora     TIMESTAMP    NOT NULL DEFAULT NOW(),
    usuario       VARCHAR(200),
    snapshot_json TEXT
);


-- =====================================================================
-- 2. MIGRAÇÕES DE SCHEMA (idempotentes)
--    Executadas como no-ops em instalação nova (tabelas recém-criadas
--    já possuem o schema correto). Em bancos existentes, aplicam
--    incrementalmente as alterações necessárias.
-- =====================================================================

-- ---------------------------------------------------------------------
-- 2a. clientes.tipo: CHAR(1) ('F'/'J') → VARCHAR(10) ('Fisica'/'Juridica')
-- ---------------------------------------------------------------------
DO $$
BEGIN
    -- Converter tipo da coluna se ainda não for VARCHAR(10)
    -- Usa pg_attribute (mais confiável que information_schema para CHAR)
    IF EXISTS (
        SELECT 1 FROM pg_attribute a
        JOIN pg_class c ON c.oid = a.attrelid
        WHERE c.relname  = 'clientes'
          AND a.attname  = 'tipo'
          AND a.atttypid = 'bpchar'::regtype   -- bpchar = CHAR(n)
    ) THEN
        ALTER TABLE clientes ALTER COLUMN tipo TYPE VARCHAR(10);
        UPDATE clientes
        SET tipo = CASE WHEN trim(tipo) = 'F' THEN 'Fisica' ELSE 'Juridica' END
        WHERE trim(tipo) IN ('F', 'J');
    END IF;

    -- Remover constraint anônimo legado gerado pelo CREATE TABLE original
    -- (PostgreSQL nomeia automaticamente como clientes_tipo_check)
    IF EXISTS (
        SELECT 1 FROM pg_constraint
        WHERE conrelid = 'clientes'::regclass
          AND conname   = 'clientes_tipo_check'
          AND contype   = 'c'
    ) THEN
        ALTER TABLE clientes DROP CONSTRAINT clientes_tipo_check;
    END IF;

    -- Garantir constraint nomeada com os valores do enum atual
    IF NOT EXISTS (
        SELECT 1 FROM information_schema.table_constraints
        WHERE table_name    = 'clientes'
          AND constraint_name = 'chk_clientes_tipo'
    ) THEN
        ALTER TABLE clientes
            ADD CONSTRAINT chk_clientes_tipo CHECK (tipo IN ('Fisica', 'Juridica'));
    END IF;
END $$;

-- ---------------------------------------------------------------------
-- 2b. servicos: colunas adicionadas na v2 (ItemComercial enriquecido)
-- ---------------------------------------------------------------------
ALTER TABLE servicos
    ADD COLUMN IF NOT EXISTS descricao      TEXT,
    ADD COLUMN IF NOT EXISTS codigo_interno VARCHAR(50),
    ADD COLUMN IF NOT EXISTS unidade_medida VARCHAR(20) NOT NULL DEFAULT 'hora';

-- ---------------------------------------------------------------------
-- 2c. itens_ordem_servico: modelo polimórfico (servico OU produto)
-- ---------------------------------------------------------------------

-- servico_id: tornar nullable (era NOT NULL na v1)
DO $$
BEGIN
    IF EXISTS (
        SELECT 1 FROM pg_attribute a
        JOIN pg_class c ON c.oid = a.attrelid
        WHERE c.relname = 'itens_ordem_servico'
          AND a.attname = 'servico_id'
          AND a.attnotnull = TRUE
    ) THEN
        ALTER TABLE itens_ordem_servico ALTER COLUMN servico_id DROP NOT NULL;
    END IF;
END $$;

-- Colunas novas (ADD COLUMN IF NOT EXISTS é no-op se já existirem)
ALTER TABLE itens_ordem_servico
    ADD COLUMN IF NOT EXISTS produto_id INTEGER REFERENCES produtos(id);

ALTER TABLE itens_ordem_servico
    ADD COLUMN IF NOT EXISTS tipo_item VARCHAR(10) NOT NULL DEFAULT 'Servico'
        CHECK (tipo_item IN ('Servico', 'Produto'));

-- item_nome: add nullable → backfill → NOT NULL
-- O bloco inteiro só executa se a coluna não existir.
DO $$
BEGIN
    IF NOT EXISTS (
        SELECT 1 FROM information_schema.columns
        WHERE table_name  = 'itens_ordem_servico'
          AND column_name = 'item_nome'
    ) THEN
        ALTER TABLE itens_ordem_servico ADD COLUMN item_nome VARCHAR(200);

        -- Backfill a partir do cadastro de serviços
        UPDATE itens_ordem_servico i
        SET item_nome = s.nome
        FROM servicos s
        WHERE i.servico_id = s.id AND i.item_nome IS NULL;

        -- Backfill a partir do cadastro de produtos
        UPDATE itens_ordem_servico i
        SET item_nome = p.nome
        FROM produtos p
        WHERE i.produto_id = p.id AND i.item_nome IS NULL;

        -- Fallback para linhas sem vínculo resolvível
        UPDATE itens_ordem_servico
        SET item_nome = 'Item'
        WHERE item_nome IS NULL;

        ALTER TABLE itens_ordem_servico ALTER COLUMN item_nome SET NOT NULL;
    END IF;
END $$;

-- ---------------------------------------------------------------------
-- 2d. Constraints nomeadas (adicionadas na v2 — verificação de existência)
-- ---------------------------------------------------------------------
DO $$
BEGIN
    IF NOT EXISTS (
        SELECT 1 FROM information_schema.table_constraints
        WHERE table_name    = 'itens_ordem_servico'
          AND constraint_name = 'chk_item_tem_um_fk'
    ) THEN
        ALTER TABLE itens_ordem_servico
            ADD CONSTRAINT chk_item_tem_um_fk CHECK (
                (servico_id IS NOT NULL AND produto_id IS NULL)
                OR (produto_id IS NOT NULL AND servico_id IS NULL)
            );
    END IF;

    IF NOT EXISTS (
        SELECT 1 FROM information_schema.table_constraints
        WHERE table_name    = 'itens_ordem_servico'
          AND constraint_name = 'chk_itens_perc_imposto'
    ) THEN
        ALTER TABLE itens_ordem_servico
            ADD CONSTRAINT chk_itens_perc_imposto
            CHECK (percentual_imposto_aplicado >= 0
                   AND percentual_imposto_aplicado <= 100);
    END IF;
END $$;


-- =====================================================================
-- 3. ÍNDICES
-- =====================================================================

CREATE INDEX IF NOT EXISTS idx_clientes_documento  ON clientes(documento);
CREATE INDEX IF NOT EXISTS idx_clientes_nome       ON clientes(nome);
CREATE INDEX IF NOT EXISTS idx_os_cliente_id       ON ordens_servico(cliente_id);
CREATE INDEX IF NOT EXISTS idx_os_data_abertura    ON ordens_servico(data_abertura);
CREATE INDEX IF NOT EXISTS idx_os_status           ON ordens_servico(status);
CREATE INDEX IF NOT EXISTS idx_itens_os_id         ON itens_ordem_servico(ordem_servico_id);
CREATE INDEX IF NOT EXISTS idx_auditoria_entidade  ON auditoria(entidade, id_registro);
CREATE INDEX IF NOT EXISTS idx_auditoria_data_hora ON auditoria(data_hora);

-- Índice parcial: apenas OS abertas/em andamento (diferencial de desempenho)
CREATE INDEX IF NOT EXISTS idx_os_ativas
    ON ordens_servico(data_abertura)
    WHERE status NOT IN ('Concluida', 'Cancelada');


-- =====================================================================
-- 4. AUDITORIA VIA TRIGGER
--    A aplicação executa SET set_config('app.usuario', login, true)
--    no início de cada transação, tornando o usuário visível ao trigger.
-- =====================================================================

CREATE OR REPLACE FUNCTION fn_audit_trigger()
RETURNS trigger AS $$
DECLARE
    v_usuario  TEXT;
    v_snapshot TEXT;
    v_id       INTEGER;
BEGIN
    v_usuario := COALESCE(
        pg_catalog.current_setting('app.usuario', true),
        SESSION_USER
    );

    IF TG_OP = 'INSERT' THEN
        v_snapshot := row_to_json(NEW)::TEXT;
        v_id       := NEW.id;
    ELSIF TG_OP = 'UPDATE' THEN
        v_snapshot := json_build_object(
            'antes',  row_to_json(OLD),
            'depois', row_to_json(NEW)
        )::TEXT;
        v_id := NEW.id;
    ELSE
        v_snapshot := row_to_json(OLD)::TEXT;
        v_id       := OLD.id;
    END IF;

    INSERT INTO auditoria (entidade, id_registro, operacao, data_hora, usuario, snapshot_json)
    VALUES (TG_TABLE_NAME, v_id, TG_OP, NOW(), v_usuario, v_snapshot);

    RETURN CASE WHEN TG_OP = 'DELETE' THEN OLD ELSE NEW END;
END;
$$ LANGUAGE plpgsql;

DROP TRIGGER IF EXISTS trg_audit_ordens_servico ON ordens_servico;
CREATE TRIGGER trg_audit_ordens_servico
    AFTER INSERT OR UPDATE OR DELETE ON ordens_servico
    FOR EACH ROW EXECUTE FUNCTION fn_audit_trigger();

DROP TRIGGER IF EXISTS trg_audit_itens_os ON itens_ordem_servico;
CREATE TRIGGER trg_audit_itens_os
    AFTER INSERT OR UPDATE OR DELETE ON itens_ordem_servico
    FOR EACH ROW EXECUTE FUNCTION fn_audit_trigger();


-- =====================================================================
-- 5. SEED — usuário administrador
--    Login: admin | Senha: admin
--    Hash: SHA-256 de "admin" em UTF-8, codificado em Base64
-- =====================================================================

-- Inserir admin se não existir
INSERT INTO usuarios (nome, login, senha_hash, is_admin, ativo)
VALUES ('Administrador', 'admin', 'jGl25bVBBBW96Qi9Te4V37Fnqchz/Eu4qB9vKrRIqRg=', TRUE, TRUE)
ON CONFLICT (login) DO NOTHING;

-- Corrigir hash incorreto gerado por versões anteriores do script
-- (só atualiza se o hash for exatamente o valor errado antigo;
--  hashes customizados são preservados)
UPDATE usuarios
SET senha_hash = 'jGl25bVBBBW96Qi9Te4V37Fnqchz/Eu4qB9vKrRIqRg='
WHERE login      = 'admin'
  AND senha_hash = 'jGl25bVBBBW96Qi9Te4V37Fuih43KMpHCP3I11nWFtA=';
