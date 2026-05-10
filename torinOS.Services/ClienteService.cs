using System.Collections.Generic;
using System.Threading.Tasks;
using torinOS.Entities;
using torinOS.Exceptions;
using torinOS.Common;
using torinOS.Infra;
using torinOS.Repositories;
using torinOS.Repositories.Interfaces;

namespace torinOS.Services
{
    public class ClienteService
    {
        private readonly IClienteRepository _repo;
        private readonly IAuditoriaRepository _auditoria;

        public ClienteService()
        {
            _repo = new ClienteRepository();
            _auditoria = new AuditoriaRepository();
        }

        public async Task SalvarAsync(Cliente cliente)
        {
            Validar(cliente);

            using (var conn = DbConnectionFactory.CreateConnection())
            {
                await conn.OpenAsync();
                using (var tx = conn.BeginTransaction())
                {
                    try
                    {
                        await DbConnectionFactory.SetAuditUserAsync(conn, tx);

                        var operacao = cliente.Id == 0 ? "INSERT" : "UPDATE";
                        if (cliente.Id == 0)
                            await _repo.InserirAsync(cliente, conn, tx);
                        else
                            await _repo.AtualizarAsync(cliente, conn, tx);

                        await _auditoria.RegistrarAsync(
                            "clientes", cliente.Id, operacao,
                            SessionContext.NomeUsuario, cliente, conn, tx);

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
                        await _auditoria.RegistrarAsync("clientes", id, "UPDATE",
                            SessionContext.NomeUsuario, null, conn, tx);
                        tx.Commit();
                    }
                    catch { tx.Rollback(); throw; }
                }
            }
        }

        public Task<bool> ExisteOsVinculadaAsync(int id) => _repo.ExisteOsVinculadaAsync(id);

        public async Task ExcluirAsync(int id)
        {
            using (var conn = DbConnectionFactory.CreateConnection())
            {
                await conn.OpenAsync();
                using (var tx = conn.BeginTransaction())
                {
                    try
                    {
                        await DbConnectionFactory.SetAuditUserAsync(conn, tx);
                        await _repo.DesativarAsync(id, conn, tx);
                        await _auditoria.RegistrarAsync("clientes", id, "DELETE",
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

        public Task<PaginatedResult<Cliente>> PesquisarAsync(
            string nome, string documento, bool? ativo, int pagina, int tamanhoPagina) =>
            _repo.PesquisarAsync(nome, documento, ativo, pagina, tamanhoPagina);

        public Task<Cliente> BuscarPorIdAsync(int id) => _repo.BuscarPorIdAsync(id);

        public Task<IList<Cliente>> ListarAtivosAsync() => _repo.ListarAtivosAsync();

        private static void Validar(Cliente c)
        {
            if (string.IsNullOrWhiteSpace(c.Nome))
                throw new BusinessException("Nome é obrigatório.");
            if (string.IsNullOrWhiteSpace(c.Documento))
                throw new BusinessException("Documento é obrigatório.");
        }
    }
}
