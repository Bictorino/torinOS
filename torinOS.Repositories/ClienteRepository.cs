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
    public class ClienteRepository : IClienteRepository
    {
        private const string SelectCols = "id, nome, documento, tipo, email, telefone, data_cadastro, ativo";

        public async Task<Cliente> BuscarPorIdAsync(int id)
        {
            using (var conn = DbConnectionFactory.CreateConnection())
            {
                await conn.OpenAsync();
                var sql = $"SELECT {SelectCols} FROM clientes WHERE id = @id";
                using (var cmd = new NpgsqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@id", id);
                    using (var r = await cmd.ExecuteReaderAsync())
                    {
                        if (await r.ReadAsync())
                        {
                            var ord = new ClienteOrd(r);
                            return Map(r, ord);
                        }
                        return null;
                    }
                }
            }
        }

        public async Task<IList<Cliente>> ListarAtivosAsync()
        {
            var lista = new List<Cliente>();
            using (var conn = DbConnectionFactory.CreateConnection())
            {
                await conn.OpenAsync();
                var sql = $"SELECT {SelectCols} FROM clientes WHERE ativo = TRUE ORDER BY nome";
                using (var cmd = new NpgsqlCommand(sql, conn))
                using (var r = await cmd.ExecuteReaderAsync())
                {
                    if (await r.ReadAsync())
                    {
                        var ord = new ClienteOrd(r);
                        do { lista.Add(Map(r, ord)); } while (await r.ReadAsync());
                    }
                }
            }
            return lista;
        }

        public async Task<PaginatedResult<Cliente>> PesquisarAsync(
            string nome, string documento, bool? ativo, int pagina, int tamanhoPagina)
        {
            var where = new StringBuilder("WHERE 1=1");
            var ps = new List<NpgsqlParameter>();

            if (!string.IsNullOrWhiteSpace(nome))
            {
                where.Append(" AND nome ILIKE @nome");
                ps.Add(new NpgsqlParameter("@nome", $"%{nome.Trim()}%"));
            }
            if (!string.IsNullOrWhiteSpace(documento))
            {
                where.Append(" AND documento ILIKE @documento");
                ps.Add(new NpgsqlParameter("@documento", $"%{documento.Trim()}%"));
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
                using (var cmd = new NpgsqlCommand($"SELECT COUNT(*) FROM clientes {where}", conn))
                {
                    foreach (var p in ps) cmd.Parameters.Add(Clone(p));
                    total = Convert.ToInt32(await cmd.ExecuteScalarAsync());
                }

                var lista = new List<Cliente>();
                var sqlData = $"SELECT {SelectCols} FROM clientes {where} ORDER BY nome LIMIT @lim OFFSET @off";
                using (var cmd = new NpgsqlCommand(sqlData, conn))
                {
                    foreach (var p in ps) cmd.Parameters.Add(Clone(p));
                    cmd.Parameters.AddWithValue("@lim", tamanhoPagina);
                    cmd.Parameters.AddWithValue("@off", (pagina - 1) * tamanhoPagina);
                    using (var r = await cmd.ExecuteReaderAsync())
                    {
                        if (await r.ReadAsync())
                        {
                            var ord = new ClienteOrd(r);
                            do { lista.Add(Map(r, ord)); } while (await r.ReadAsync());
                        }
                    }
                }

                return new PaginatedResult<Cliente> { Items = lista, Total = total };
            }
        }

        public async Task InserirAsync(Cliente c, DbConnection conn, DbTransaction tx)
        {
            const string sql = @"
                INSERT INTO clientes (nome, documento, tipo, email, telefone, data_cadastro, ativo)
                VALUES (@nome, @documento, @tipo, @email, @telefone, @dataCadastro, @ativo)
                RETURNING id";
            var npConn = (NpgsqlConnection)conn;
            var npTx = (NpgsqlTransaction)tx;
            using (var cmd = new NpgsqlCommand(sql, npConn, npTx))
            {
                AddParams(cmd, c);
                c.Id = Convert.ToInt32(await cmd.ExecuteScalarAsync());
            }
        }

        public async Task AtualizarAsync(Cliente c, DbConnection conn, DbTransaction tx)
        {
            const string sql = @"
                UPDATE clientes
                SET nome=@nome, documento=@documento, tipo=@tipo,
                    email=@email, telefone=@telefone, ativo=@ativo
                WHERE id=@id";
            var npConn = (NpgsqlConnection)conn;
            var npTx = (NpgsqlTransaction)tx;
            using (var cmd = new NpgsqlCommand(sql, npConn, npTx))
            {
                AddParams(cmd, c);
                cmd.Parameters.AddWithValue("@id", c.Id);
                await cmd.ExecuteNonQueryAsync();
            }
        }

        public async Task DesativarAsync(int id, DbConnection conn, DbTransaction tx)
        {
            var npConn = (NpgsqlConnection)conn;
            var npTx = (NpgsqlTransaction)tx;
            using (var cmd = new NpgsqlCommand("UPDATE clientes SET ativo=FALSE WHERE id=@id", npConn, npTx))
            {
                cmd.Parameters.AddWithValue("@id", id);
                await cmd.ExecuteNonQueryAsync();
            }
        }

        public async Task AtivarAsync(int id, DbConnection conn, DbTransaction tx)
        {
            var npConn = (NpgsqlConnection)conn;
            var npTx = (NpgsqlTransaction)tx;
            using (var cmd = new NpgsqlCommand("UPDATE clientes SET ativo=TRUE WHERE id=@id", npConn, npTx))
            {
                cmd.Parameters.AddWithValue("@id", id);
                await cmd.ExecuteNonQueryAsync();
            }
        }

        public async Task<bool> ExisteOsVinculadaAsync(int clienteId)
        {
            using (var conn = DbConnectionFactory.CreateConnection())
            {
                await conn.OpenAsync();
                const string sql = "SELECT EXISTS(SELECT 1 FROM ordens_servico WHERE cliente_id=@id)";
                using (var cmd = new NpgsqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@id", clienteId);
                    return (bool)await cmd.ExecuteScalarAsync();
                }
            }
        }

        private static void AddParams(NpgsqlCommand cmd, Cliente c)
        {
            cmd.Parameters.AddWithValue("@nome", c.Nome);
            cmd.Parameters.AddWithValue("@documento", c.Documento);
            cmd.Parameters.AddWithValue("@tipo", c.Tipo.ToString());
            cmd.Parameters.AddWithValue("@email", (object)c.Email ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@telefone", (object)c.Telefone ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@dataCadastro", c.DataCadastro);
            cmd.Parameters.AddWithValue("@ativo", c.Ativo);
        }

        private static Cliente Map(DbDataReader r, ClienteOrd o) => new Cliente
        {
            Id           = r.GetInt32(o.Id),
            Nome         = r.GetString(o.Nome),
            Documento    = r.GetString(o.Documento),
            Tipo         = ParseTipoPessoa(r.GetString(o.Tipo)),
            Email        = r.IsDBNull(o.Email) ? null : r.GetString(o.Email),
            Telefone     = r.IsDBNull(o.Telefone) ? null : r.GetString(o.Telefone),
            DataCadastro = r.GetDateTime(o.DataCadastro),
            Ativo        = r.GetBoolean(o.Ativo)
        };

        private readonly struct ClienteOrd
        {
            public readonly int Id, Nome, Documento, Tipo, Email, Telefone, DataCadastro, Ativo;
            internal ClienteOrd(DbDataReader r)
            {
                Id           = r.GetOrdinal("id");
                Nome         = r.GetOrdinal("nome");
                Documento    = r.GetOrdinal("documento");
                Tipo         = r.GetOrdinal("tipo");
                Email        = r.GetOrdinal("email");
                Telefone     = r.GetOrdinal("telefone");
                DataCadastro = r.GetOrdinal("data_cadastro");
                Ativo        = r.GetOrdinal("ativo");
            }
        }

        private static TipoPessoa ParseTipoPessoa(string valor)
        {
            switch (valor)
            {
                case "F":
                case "Fisica": return TipoPessoa.Fisica;
                default:       return TipoPessoa.Juridica;
            }
        }

        private static NpgsqlParameter Clone(NpgsqlParameter p) =>
            new NpgsqlParameter(p.ParameterName, p.Value);
    }
}
