using System;
using System.Collections.Generic;
using System.Data.Common;
using System.Threading.Tasks;
using Npgsql;
using torinOS.Common;
using torinOS.Infra;
using torinOS.Repositories.Interfaces;

namespace torinOS.Repositories
{
    public class RelatorioRepository : IRelatorioRepository
    {
        private const string SqlRelatorio = @"
            SELECT
                c.nome                                                        AS cliente_nome,
                os.id                                                         AS os_id,
                os.data_abertura,
                os.status,
                os.valor_total,
                COALESCE(
                    SUM(i.valor_total_item - (i.quantidade * i.valor_unitario)),
                    0
                )                                                             AS total_impostos
            FROM  ordens_servico os
            JOIN  clientes c              ON c.id  = os.cliente_id
            LEFT JOIN itens_ordem_servico i ON i.ordem_servico_id = os.id
            WHERE
                (@de        IS NULL OR os.data_abertura >= @de)
                AND (@ate   IS NULL OR os.data_abertura <  @ate)
                AND (@clienteId IS NULL OR os.cliente_id = @clienteId)
                AND (@status    IS NULL OR os.status     = @status)
            GROUP BY c.nome, os.id, os.data_abertura, os.status, os.valor_total
            ORDER BY c.nome, os.data_abertura";

        public async Task<List<RelatorioOsItem>> BuscarAsync(
            DateTime? de,
            DateTime? ate,
            int?      clienteId,
            string    status)
        {
            var lista = new List<RelatorioOsItem>();

            using (var conn = DbConnectionFactory.CreateConnection())
            {
                await conn.OpenAsync();
                using (var cmd = new NpgsqlCommand(SqlRelatorio, conn))
                {
                    cmd.Parameters.Add(new NpgsqlParameter("@de",        NpgsqlTypes.NpgsqlDbType.Timestamp) { Value = (object)de        ?? DBNull.Value });
                    cmd.Parameters.Add(new NpgsqlParameter("@ate",       NpgsqlTypes.NpgsqlDbType.Timestamp) { Value = (object)ate        ?? DBNull.Value });
                    cmd.Parameters.Add(new NpgsqlParameter("@clienteId", NpgsqlTypes.NpgsqlDbType.Integer)   { Value = (object)clienteId  ?? DBNull.Value });
                    cmd.Parameters.Add(new NpgsqlParameter("@status",    NpgsqlTypes.NpgsqlDbType.Varchar)   { Value = (object)status     ?? DBNull.Value });

                    using (var r = await cmd.ExecuteReaderAsync())
                    {
                        if (await r.ReadAsync())
                        {
                            var ord = new RelatorioOrd(r);
                            do { lista.Add(Map(r, ord)); }
                            while (await r.ReadAsync());
                        }
                    }
                }
            }

            return lista;
        }

        private static RelatorioOsItem Map(DbDataReader r, RelatorioOrd o) =>
            new RelatorioOsItem
            {
                ClienteNome   = r.GetString(o.ClienteNome),
                OsId          = r.GetInt32(o.OsId),
                DataAbertura  = r.GetDateTime(o.DataAbertura),
                Status        = r.GetString(o.Status),
                ValorTotal    = r.GetDecimal(o.ValorTotal),
                TotalImpostos = r.GetDecimal(o.TotalImpostos),
            };

        private readonly struct RelatorioOrd
        {
            public readonly int ClienteNome, OsId, DataAbertura, Status, ValorTotal, TotalImpostos;

            internal RelatorioOrd(DbDataReader r)
            {
                ClienteNome   = r.GetOrdinal("cliente_nome");
                OsId          = r.GetOrdinal("os_id");
                DataAbertura  = r.GetOrdinal("data_abertura");
                Status        = r.GetOrdinal("status");
                ValorTotal    = r.GetOrdinal("valor_total");
                TotalImpostos = r.GetOrdinal("total_impostos");
            }
        }
    }
}
