using System;
using System.Collections.Generic;
using System.Data.Common;
using System.Text;
using System.Threading.Tasks;
using Npgsql;
using torinOS.Entities;
using torinOS.Common;
using torinOS.Infra;
using torinOS.Repositories.Interfaces;

namespace torinOS.Repositories
{
    public class ServicoRepository : IServicoRepository
    {
        private const string SelectCols =
            "id, nome, descricao, codigo_interno, valor_base, percentual_imposto, unidade_medida, ativo";

        public async Task<Servico> BuscarPorIdAsync(int id)
        {
            using (var conn = DbConnectionFactory.CreateConnection())
            {
                await conn.OpenAsync();
                var sql = $"SELECT {SelectCols} FROM servicos WHERE id = @id";
                using (var cmd = new NpgsqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@id", id);
                    using (var r = await cmd.ExecuteReaderAsync())
                    {
                        if (await r.ReadAsync())
                        {
                            var ord = new ServicoOrd(r);
                            return Map(r, ord);
                        }
                        return null;
                    }
                }
            }
        }

        public async Task<IList<Servico>> ListarAtivosAsync()
        {
            var lista = new List<Servico>();
            using (var conn = DbConnectionFactory.CreateConnection())
            {
                await conn.OpenAsync();
                var sql = $"SELECT {SelectCols} FROM servicos WHERE ativo = TRUE ORDER BY nome";
                using (var cmd = new NpgsqlCommand(sql, conn))
                using (var r = await cmd.ExecuteReaderAsync())
                {
                    if (await r.ReadAsync())
                    {
                        var ord = new ServicoOrd(r);
                        do { lista.Add(Map(r, ord)); } while (await r.ReadAsync());
                    }
                }
            }
            return lista;
        }

        public async Task<PaginatedResult<Servico>> PesquisarAsync(
            string nome, bool? ativo, int pagina, int tamanhoPagina)
        {
            var where = new StringBuilder("WHERE 1=1");
            var ps = new List<NpgsqlParameter>();

            if (!string.IsNullOrWhiteSpace(nome))
            {
                where.Append(" AND nome ILIKE @nome");
                ps.Add(new NpgsqlParameter("@nome", $"%{nome.Trim()}%"));
            }
            if (ativo.HasValue)
            {
                where.Append(" AND ativo = @ativo");
                ps.Add(new NpgsqlParameter("@ativo", ativo.Value));
            }

            using (var conn = DbConnectionFactory.CreateConnection())
            {
                await conn.OpenAsync();

                var total = 0;
                using (var cmd = new NpgsqlCommand($"SELECT COUNT(*) FROM servicos {where}", conn))
                {
                    foreach (var p in ps) cmd.Parameters.Add(Clone(p));
                    total = Convert.ToInt32(await cmd.ExecuteScalarAsync());
                }

                var lista = new List<Servico>();
                var sqlData = $"SELECT {SelectCols} FROM servicos {where} ORDER BY nome LIMIT @lim OFFSET @off";
                using (var cmd = new NpgsqlCommand(sqlData, conn))
                {
                    foreach (var p in ps) cmd.Parameters.Add(Clone(p));
                    cmd.Parameters.AddWithValue("@lim", tamanhoPagina);
                    cmd.Parameters.AddWithValue("@off", (pagina - 1) * tamanhoPagina);
                    using (var r = await cmd.ExecuteReaderAsync())
                    {
                        if (await r.ReadAsync())
                        {
                            var ord = new ServicoOrd(r);
                            do { lista.Add(Map(r, ord)); } while (await r.ReadAsync());
                        }
                    }
                }

                return new PaginatedResult<Servico> { Items = lista, Total = total };
            }
        }

        public async Task InserirAsync(Servico s, DbConnection conn, DbTransaction tx)
        {
            const string sql = @"
                INSERT INTO servicos (nome, descricao, codigo_interno, valor_base, percentual_imposto, unidade_medida, ativo)
                VALUES (@nome, @descricao, @codigoInterno, @valorBase, @percentual, @unidadeMedida, @ativo)
                RETURNING id";
            var npConn = (NpgsqlConnection)conn;
            var npTx = (NpgsqlTransaction)tx;
            using (var cmd = new NpgsqlCommand(sql, npConn, npTx))
            {
                AddParams(cmd, s);
                s.Id = Convert.ToInt32(await cmd.ExecuteScalarAsync());
            }
        }

        public async Task AtualizarAsync(Servico s, DbConnection conn, DbTransaction tx)
        {
            const string sql = @"
                UPDATE servicos
                SET nome=@nome, descricao=@descricao, codigo_interno=@codigoInterno,
                    valor_base=@valorBase, percentual_imposto=@percentual,
                    unidade_medida=@unidadeMedida, ativo=@ativo
                WHERE id=@id";
            var npConn = (NpgsqlConnection)conn;
            var npTx = (NpgsqlTransaction)tx;
            using (var cmd = new NpgsqlCommand(sql, npConn, npTx))
            {
                AddParams(cmd, s);
                cmd.Parameters.AddWithValue("@id", s.Id);
                await cmd.ExecuteNonQueryAsync();
            }
        }

        public async Task DesativarAsync(int id, DbConnection conn, DbTransaction tx)
        {
            var npConn = (NpgsqlConnection)conn;
            var npTx = (NpgsqlTransaction)tx;
            using (var cmd = new NpgsqlCommand("UPDATE servicos SET ativo=FALSE WHERE id=@id", npConn, npTx))
            {
                cmd.Parameters.AddWithValue("@id", id);
                await cmd.ExecuteNonQueryAsync();
            }
        }

        public async Task AtivarAsync(int id, DbConnection conn, DbTransaction tx)
        {
            var npConn = (NpgsqlConnection)conn;
            var npTx = (NpgsqlTransaction)tx;
            using (var cmd = new NpgsqlCommand("UPDATE servicos SET ativo=TRUE WHERE id=@id", npConn, npTx))
            {
                cmd.Parameters.AddWithValue("@id", id);
                await cmd.ExecuteNonQueryAsync();
            }
        }

        private static void AddParams(NpgsqlCommand cmd, Servico s)
        {
            cmd.Parameters.AddWithValue("@nome", s.Nome);
            cmd.Parameters.AddWithValue("@descricao", (object)s.Descricao ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@codigoInterno", (object)s.CodigoInterno ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@valorBase", s.ValorBase);
            cmd.Parameters.AddWithValue("@percentual", s.PercentualImposto);
            cmd.Parameters.AddWithValue("@unidadeMedida", (object)s.UnidadeMedida ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@ativo", s.Ativo);
        }

        private static Servico Map(DbDataReader r, ServicoOrd o) => new Servico
        {
            Id                = r.GetInt32(o.Id),
            Nome              = r.GetString(o.Nome),
            Descricao         = r.IsDBNull(o.Descricao) ? null : r.GetString(o.Descricao),
            CodigoInterno     = r.IsDBNull(o.CodigoInterno) ? null : r.GetString(o.CodigoInterno),
            ValorBase         = r.GetDecimal(o.ValorBase),
            PercentualImposto = r.GetDecimal(o.PercentualImposto),
            UnidadeMedida     = r.IsDBNull(o.UnidadeMedida) ? "hora" : r.GetString(o.UnidadeMedida),
            Ativo             = r.GetBoolean(o.Ativo)
        };

        private readonly struct ServicoOrd
        {
            public readonly int Id, Nome, Descricao, CodigoInterno, ValorBase, PercentualImposto, UnidadeMedida, Ativo;
            internal ServicoOrd(DbDataReader r)
            {
                Id                = r.GetOrdinal("id");
                Nome              = r.GetOrdinal("nome");
                Descricao         = r.GetOrdinal("descricao");
                CodigoInterno     = r.GetOrdinal("codigo_interno");
                ValorBase         = r.GetOrdinal("valor_base");
                PercentualImposto = r.GetOrdinal("percentual_imposto");
                UnidadeMedida     = r.GetOrdinal("unidade_medida");
                Ativo             = r.GetOrdinal("ativo");
            }
        }

        private static NpgsqlParameter Clone(NpgsqlParameter p) =>
            new NpgsqlParameter(p.ParameterName, p.Value);
    }
}
