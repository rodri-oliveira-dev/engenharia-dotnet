\set ON_ERROR_STOP on
SET search_path TO c10_lab;

\echo 'Plano medido antes do índice composto'
EXPLAIN (ANALYZE, BUFFERS)
SELECT id, criado_em, total
FROM pedido
WHERE tenant_id = 42
  AND status = 'aberto'
ORDER BY criado_em DESC
LIMIT 50;

CREATE INDEX ix_pedido_tenant_status_criado
    ON pedido (tenant_id, status, criado_em DESC);
ANALYZE pedido;

\echo 'Plano medido depois do índice composto'
EXPLAIN (ANALYZE, BUFFERS)
SELECT id, criado_em, total
FROM pedido
WHERE tenant_id = 42
  AND status = 'aberto'
ORDER BY criado_em DESC
LIMIT 50;

\echo 'Apenas criado_em não possui a coluna inicial do índice'
EXPLAIN (ANALYZE, BUFFERS)
SELECT id, criado_em, total
FROM pedido
WHERE criado_em >= TIMESTAMPTZ '2026-03-01 00:00:00Z'
ORDER BY criado_em DESC
LIMIT 50;

\echo 'Comparação do dia de negócio por faixa e expressão de fuso fixo'
CREATE INDEX ix_pedido_criado ON pedido (criado_em);
CREATE INDEX ix_pedido_data_local
    ON pedido (((criado_em AT TIME ZONE 'America/Sao_Paulo')::date));
ANALYZE pedido;

EXPLAIN (ANALYZE, BUFFERS)
SELECT id, criado_em, total
FROM pedido
WHERE criado_em >= (TIMESTAMP '2026-03-01 00:00:00'
                     AT TIME ZONE 'America/Sao_Paulo')
  AND criado_em <  (TIMESTAMP '2026-03-02 00:00:00'
                     AT TIME ZONE 'America/Sao_Paulo');

EXPLAIN (ANALYZE, BUFFERS)
SELECT id, criado_em, total
FROM pedido
WHERE (criado_em AT TIME ZONE 'America/Sao_Paulo')::date = DATE '2026-03-01';

DO $$
DECLARE
    por_faixa bigint[];
    por_data bigint[];
BEGIN
    SELECT array_agg(id ORDER BY id) INTO por_faixa
    FROM pedido
    WHERE criado_em >= (TIMESTAMP '2026-03-01 00:00:00'
                         AT TIME ZONE 'America/Sao_Paulo')
      AND criado_em <  (TIMESTAMP '2026-03-02 00:00:00'
                         AT TIME ZONE 'America/Sao_Paulo');

    SELECT array_agg(id ORDER BY id) INTO por_data
    FROM pedido
    WHERE (criado_em AT TIME ZONE 'America/Sao_Paulo')::date = DATE '2026-03-01';

    IF por_faixa IS NULL OR por_faixa IS DISTINCT FROM por_data THEN
        RAISE EXCEPTION 'As consultas devem retornar os mesmos registros do dia local';
    END IF;
END;
$$;
