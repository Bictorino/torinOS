using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using torinOS.Entities;
using torinOS.Exceptions;
using torinOS.Common;
using torinOS.Infra;
using torinOS.Repositories;
using torinOS.Repositories.Interfaces;

namespace torinOS.Services
{
    public class OrdemServicoService
    {
        private readonly IOrdemServicoRepository _osRepo;
        private readonly IAuditoriaRepository _auditoria;

        public OrdemServicoService()
        {
            _osRepo = new OrdemServicoRepository();
            _auditoria = new AuditoriaRepository();
        }

        public async Task SalvarAsync(OrdemServico os)
        {
            Validar(os);
            os.RecalcularTotal();

            using (var conn = DbConnectionFactory.CreateConnection())
            {
                await conn.OpenAsync();
                using (var tx = conn.BeginTransaction())
                {
                    try
                    {
                        await DbConnectionFactory.SetAuditUserAsync(conn, tx);

                        if (os.Id == 0)
                        {
                            await _osRepo.InserirAsync(os, conn, tx);
                            await _auditoria.RegistrarAsync("ordens_servico", os.Id, "INSERT",
                                SessionContext.NomeUsuario, os, conn, tx);
                        }
                        else
                        {
                            var osAtual = await _osRepo.BuscarPorIdAsync(os.Id);
                            if (osAtual == null)
                                throw new BusinessException("Ordem de serviço não encontrada.");

                            if (!osAtual.PodeEditarItens)
                                throw new BusinessException(
                                    $"Não é possível editar uma OS com status '{osAtual.Status}'.");

                            var statusAnterior = osAtual.Status.ToString();

                            if (os.Status != osAtual.Status)
                            {
                                var transicoesValidas = osAtual.TransicoesValidas();
                                if (!transicoesValidas.Contains(os.Status))
                                    throw new BusinessException(
                                        $"Transição de '{osAtual.Status}' para '{os.Status}' não é permitida.");
                            }

                            await _osRepo.AtualizarAsync(os, statusAnterior, conn, tx);
                            await _auditoria.RegistrarAsync("ordens_servico", os.Id, "UPDATE",
                                SessionContext.NomeUsuario, os, conn, tx);
                        }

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

        public async Task<OrdemServico> BuscarComItensAsync(int id)
        {
            var os = await _osRepo.BuscarPorIdAsync(id);
            if (os == null) return null;
            os.Itens = (List<ItemOrdemServico>)await _osRepo.CarregarItensAsync(id);
            return os;
        }

        public Task<PaginatedResult<OrdemServico>> PesquisarAsync(
            DateTime? dataInicio, DateTime? dataFim,
            int? clienteId, StatusOS? status,
            int pagina, int tamanhoPagina) =>
            _osRepo.PesquisarAsync(dataInicio, dataFim, clienteId, status, pagina, tamanhoPagina);

        private static void Validar(OrdemServico os)
        {
            if (os.ClienteId <= 0)
                throw new BusinessException("Selecione um cliente.");

            if (os.Status == StatusOS.Concluida && os.ValorTotal == 0)
                throw new BusinessException("Não é possível concluir uma OS com valor total igual a zero.");
        }
    }
}
