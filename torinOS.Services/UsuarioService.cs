using System;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using torinOS.Entities;
using torinOS.Exceptions;
using torinOS.Common;
using torinOS.Infra;
using torinOS.Repositories;
using torinOS.Repositories.Interfaces;

namespace torinOS.Services
{
    public class UsuarioService
    {
        private readonly IUsuarioRepository _repo;
        private readonly IAuditoriaRepository _auditoria;

        public UsuarioService()
        {
            _repo = new UsuarioRepository();
            _auditoria = new AuditoriaRepository();
        }

        public async Task<Usuario> AutenticarAsync(string login, string senha)
        {
            if (string.IsNullOrWhiteSpace(login) || string.IsNullOrWhiteSpace(senha))
                throw new BusinessException("Informe login e senha.");

            var usuario = await _repo.BuscarPorLoginAsync(login.Trim());
            if (usuario == null || !usuario.Ativo)
                throw new BusinessException("Usuário não encontrado ou inativo.");

            if (usuario.SenhaHash != HashSenha(senha))
                throw new BusinessException("Senha incorreta.");

            return usuario;
        }

        public async Task SalvarAsync(Usuario usuario, string novaSenhaTexto = null)
        {
            Validar(usuario);

            if (usuario.Id == 0 && string.IsNullOrWhiteSpace(novaSenhaTexto))
                throw new BusinessException("Informe a senha para o novo usuário.");

            if (!string.IsNullOrWhiteSpace(novaSenhaTexto))
                usuario.SenhaHash = HashSenha(novaSenhaTexto);

            using (var conn = DbConnectionFactory.CreateConnection())
            {
                await conn.OpenAsync();
                using (var tx = conn.BeginTransaction())
                {
                    try
                    {
                        await DbConnectionFactory.SetAuditUserAsync(conn, tx);

                        var operacao = usuario.Id == 0 ? "INSERT" : "UPDATE";
                        if (usuario.Id == 0)
                            await _repo.InserirAsync(usuario, conn, tx);
                        else
                            await _repo.AtualizarAsync(usuario, conn, tx);

                        await _auditoria.RegistrarAsync(
                            "usuarios", usuario.Id, operacao,
                            SessionContext.NomeUsuario,
                            new { usuario.Id, usuario.Nome, usuario.Login, usuario.IsAdmin, usuario.Ativo },
                            conn, tx);

                        tx.Commit();
                    }
                    catch
                    {
                        tx.Rollback();
                        throw;
                    }
                }
            }
        }

        public async Task AtivarAsync(int id)
        {
            using (var conn = DbConnectionFactory.CreateConnection())
            {
                await conn.OpenAsync();
                using (var tx = conn.BeginTransaction())
                {
                    try
                    {
                        await DbConnectionFactory.SetAuditUserAsync(conn, tx);
                        await _repo.AtivarAsync(id, conn, tx);
                        await _auditoria.RegistrarAsync("usuarios", id, "UPDATE",
                            SessionContext.NomeUsuario, null, conn, tx);
                        tx.Commit();
                    }
                    catch { tx.Rollback(); throw; }
                }
            }
        }

        public async Task DesativarAsync(int id)
        {
            if (id == SessionContext.UsuarioAtual?.Id)
                throw new BusinessException("Não é possível desativar o próprio usuário logado.");

            using (var conn = DbConnectionFactory.CreateConnection())
            {
                await conn.OpenAsync();
                using (var tx = conn.BeginTransaction())
                {
                    try
                    {
                        await DbConnectionFactory.SetAuditUserAsync(conn, tx);
                        await _repo.DesativarAsync(id, conn, tx);
                        await _auditoria.RegistrarAsync("usuarios", id, "DELETE",
                            SessionContext.NomeUsuario, null, conn, tx);
                        tx.Commit();
                    }
                    catch
                    {
                        tx.Rollback();
                        throw;
                    }
                }
            }
        }

        public Task<PaginatedResult<Usuario>> PesquisarAsync(
            string nome, string login, bool? ativo, int pagina, int tamanhoPagina) =>
            _repo.PesquisarAsync(nome, login, ativo, pagina, tamanhoPagina);

        public Task<Usuario> BuscarPorIdAsync(int id) => _repo.BuscarPorIdAsync(id);

        public Task<bool> ExisteAlgumUsuarioAsync() => _repo.ExisteAlgumUsuarioAsync();

        public static string HashSenha(string senha)
        {
            using (var sha256 = SHA256.Create())
            {
                var bytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(senha));
                return Convert.ToBase64String(bytes);
            }
        }

        private static void Validar(Usuario u)
        {
            if (string.IsNullOrWhiteSpace(u.Nome))
                throw new BusinessException("Nome é obrigatório.");
            if (string.IsNullOrWhiteSpace(u.Login))
                throw new BusinessException("Login é obrigatório.");
        }
    }
}
