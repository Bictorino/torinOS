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
    public class UsuarioRepository : IUsuarioRepository
    {
        private const string SelectCols = "id, nome, login, senha_hash, is_admin, ativo";

        public async Task<Usuario> BuscarPorIdAsync(int id)
        {
            using (var conn = DbConnectionFactory.CreateConnection())
            {
                await conn.OpenAsync();
                var sql = $"SELECT {SelectCols} FROM usuarios WHERE id = @id";
                using (var cmd = new NpgsqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@id", id);
                    using (var r = await cmd.ExecuteReaderAsync())
                    {
                        if (await r.ReadAsync())
                        {
                            var ord = new UsuarioOrd(r);
                            return Map(r, ord);
                        }
                        return null;
                    }
                }
            }
        }

        public async Task<Usuario> BuscarPorLoginAsync(string login)
        {
            using (var conn = DbConnectionFactory.CreateConnection())
            {
                await conn.OpenAsync();
                var sql = $"SELECT {SelectCols} FROM usuarios WHERE login = @login";
                using (var cmd = new NpgsqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@login", login);
                    using (var r = await cmd.ExecuteReaderAsync())
                    {
                        if (await r.ReadAsync())
                        {
                            var ord = new UsuarioOrd(r);
                            return Map(r, ord);
                        }
                        return null;
                    }
                }
            }
        }

        public async Task<bool> ExisteAlgumUsuarioAsync()
        {
            using (var conn = DbConnectionFactory.CreateConnection())
            {
                await conn.OpenAsync();
                using (var cmd = new NpgsqlCommand("SELECT EXISTS(SELECT 1 FROM usuarios)", conn))
                    return (bool)await cmd.ExecuteScalarAsync();
            }
        }

        public async Task<PaginatedResult<Usuario>> PesquisarAsync(
            string nome, string login, bool? ativo, int pagina, int tamanhoPagina)
        {
            var where = new StringBuilder("WHERE 1=1");
            var ps = new List<NpgsqlParameter>();

            if (!string.IsNullOrWhiteSpace(nome))
            {
                where.Append(" AND nome ILIKE @nome");
                ps.Add(new NpgsqlParameter("@nome", $"%{nome.Trim()}%"));
            }
            if (!string.IsNullOrWhiteSpace(login))
            {
                where.Append(" AND login ILIKE @login");
                ps.Add(new NpgsqlParameter("@login", $"%{login.Trim()}%"));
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
                using (var cmd = new NpgsqlCommand($"SELECT COUNT(*) FROM usuarios {where}", conn))
                {
                    foreach (var p in ps) cmd.Parameters.Add(Clone(p));
                    total = Convert.ToInt32(await cmd.ExecuteScalarAsync());
                }

                var lista = new List<Usuario>();
                var sqlData = $"SELECT {SelectCols} FROM usuarios {where} ORDER BY nome LIMIT @lim OFFSET @off";
                using (var cmd = new NpgsqlCommand(sqlData, conn))
                {
                    foreach (var p in ps) cmd.Parameters.Add(Clone(p));
                    cmd.Parameters.AddWithValue("@lim", tamanhoPagina);
                    cmd.Parameters.AddWithValue("@off", (pagina - 1) * tamanhoPagina);
                    using (var r = await cmd.ExecuteReaderAsync())
                    {
                        if (await r.ReadAsync())
                        {
                            var ord = new UsuarioOrd(r);
                            do { lista.Add(Map(r, ord)); } while (await r.ReadAsync());
                        }
                    }
                }

                return new PaginatedResult<Usuario> { Items = lista, Total = total };
            }
        }

        public async Task InserirAsync(Usuario u, DbConnection conn, DbTransaction tx)
        {
            const string sql = @"
                INSERT INTO usuarios (nome, login, senha_hash, is_admin, ativo)
                VALUES (@nome, @login, @senhaHash, @isAdmin, @ativo)
                RETURNING id";
            var npConn = (NpgsqlConnection)conn;
            var npTx = (NpgsqlTransaction)tx;
            using (var cmd = new NpgsqlCommand(sql, npConn, npTx))
            {
                AddParams(cmd, u);
                u.Id = Convert.ToInt32(await cmd.ExecuteScalarAsync());
            }
        }

        public async Task AtualizarAsync(Usuario u, DbConnection conn, DbTransaction tx)
        {
            const string sql = @"
                UPDATE usuarios
                SET nome=@nome, login=@login, senha_hash=@senhaHash, is_admin=@isAdmin, ativo=@ativo
                WHERE id=@id";
            var npConn = (NpgsqlConnection)conn;
            var npTx = (NpgsqlTransaction)tx;
            using (var cmd = new NpgsqlCommand(sql, npConn, npTx))
            {
                AddParams(cmd, u);
                cmd.Parameters.AddWithValue("@id", u.Id);
                await cmd.ExecuteNonQueryAsync();
            }
        }

        public async Task DesativarAsync(int id, DbConnection conn, DbTransaction tx)
        {
            var npConn = (NpgsqlConnection)conn;
            var npTx = (NpgsqlTransaction)tx;
            using (var cmd = new NpgsqlCommand("UPDATE usuarios SET ativo=FALSE WHERE id=@id", npConn, npTx))
            {
                cmd.Parameters.AddWithValue("@id", id);
                await cmd.ExecuteNonQueryAsync();
            }
        }

        public async Task AtivarAsync(int id, DbConnection conn, DbTransaction tx)
        {
            var npConn = (NpgsqlConnection)conn;
            var npTx = (NpgsqlTransaction)tx;
            using (var cmd = new NpgsqlCommand("UPDATE usuarios SET ativo=TRUE WHERE id=@id", npConn, npTx))
            {
                cmd.Parameters.AddWithValue("@id", id);
                await cmd.ExecuteNonQueryAsync();
            }
        }

        private static void AddParams(NpgsqlCommand cmd, Usuario u)
        {
            cmd.Parameters.AddWithValue("@nome", u.Nome);
            cmd.Parameters.AddWithValue("@login", u.Login);
            cmd.Parameters.AddWithValue("@senhaHash", u.SenhaHash);
            cmd.Parameters.AddWithValue("@isAdmin", u.IsAdmin);
            cmd.Parameters.AddWithValue("@ativo", u.Ativo);
        }

        private static Usuario Map(DbDataReader r, UsuarioOrd o) => new Usuario
        {
            Id       = r.GetInt32(o.Id),
            Nome     = r.GetString(o.Nome),
            Login    = r.GetString(o.Login),
            SenhaHash = r.GetString(o.SenhaHash),
            IsAdmin  = r.GetBoolean(o.IsAdmin),
            Ativo    = r.GetBoolean(o.Ativo)
        };

        private readonly struct UsuarioOrd
        {
            public readonly int Id, Nome, Login, SenhaHash, IsAdmin, Ativo;
            internal UsuarioOrd(DbDataReader r)
            {
                Id        = r.GetOrdinal("id");
                Nome      = r.GetOrdinal("nome");
                Login     = r.GetOrdinal("login");
                SenhaHash = r.GetOrdinal("senha_hash");
                IsAdmin   = r.GetOrdinal("is_admin");
                Ativo     = r.GetOrdinal("ativo");
            }
        }

        private static NpgsqlParameter Clone(NpgsqlParameter p) =>
            new NpgsqlParameter(p.ParameterName, p.Value);
    }
}
