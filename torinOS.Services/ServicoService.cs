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
    public class ServicoService
    {
        private readonly IServicoRepository _repo;
        private readonly IAuditoriaRepository _auditoria;

        public ServicoService()
        {
            _repo = new ServicoRepository();
            _auditoria = new AuditoriaRepository();
        }

        public async Task SalvarAsync(Servico servico)
        {
            Validar(servico);

            using (var conn = DbConnectionFactory.CreateConnection())
            {
                await conn.OpenAsync();
                using (var tx = conn.BeginTransaction())
                {
                    try
                    {
                        await DbConnectionFactory.SetAuditUserAsync(conn, tx);

                        var operacao = servico.Id == 0 ? "INSERT" : "UPDATE";
                        if (servico.Id == 0)
                            await _repo.InserirAsync(servico, conn, tx);
                        else
                            await _repo.AtualizarAsync(servico, conn, tx);

                        await _auditoria.RegistrarAsync(
                            "servicos", servico.Id, operacao,
                            SessionContext.NomeUsuario, servico, conn, tx);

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
                        await _auditoria.RegistrarAsync("servicos", id, "UPDATE",
                            SessionContext.NomeUsuario, null, conn, tx);
                        tx.Commit();
                    }
                    catch { tx.Rollback(); throw; }
                }
            }
        }

        public async Task DesativarAsync(int id)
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
                        await _auditoria.RegistrarAsync("servicos", id, "DELETE",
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

        public Task<PaginatedResult<Servico>> PesquisarAsync(
            string nome, bool? ativo, int pagina, int tamanhoPagina) =>
            _repo.PesquisarAsync(nome, ativo, pagina, tamanhoPagina);

        public Task<Servico> BuscarPorIdAsync(int id) => _repo.BuscarPorIdAsync(id);

        public Task<IList<Servico>> ListarAtivosAsync() => _repo.ListarAtivosAsync();

        private static void Validar(Servico s)
        {
            if (string.IsNullOrWhiteSpace(s.Nome))
                throw new BusinessException("Nome é obrigatório.");
            if (s.ValorBase <= 0)
                throw new BusinessException("Valor base deve ser maior que zero.");
            if (s.PercentualImposto < 0 || s.PercentualImposto > 100)
                throw new BusinessException("Percentual de imposto deve estar entre 0 e 100.");
        }
    }
}
