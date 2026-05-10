using System;
using System.Collections.Generic;
using System.Data.Common;
using System.Threading.Tasks;
using torinOS.Entities;
using torinOS.Common;

namespace torinOS.Repositories.Interfaces
{
    public interface IOrdemServicoRepository
    {
        Task<OrdemServico> BuscarPorIdAsync(int id);
        Task<IList<ItemOrdemServico>> CarregarItensAsync(int ordemServicoId);
        Task<PaginatedResult<OrdemServico>> PesquisarAsync(
            DateTime? dataInicio, DateTime? dataFim,
            int? clienteId, StatusOS? status,
            int pagina, int tamanhoPagina);
        Task<int> InserirAsync(OrdemServico os, DbConnection conn, DbTransaction tx);
        Task AtualizarAsync(OrdemServico os, string statusAnterior, DbConnection conn, DbTransaction tx);
        Task<bool> ExisteOsParaClienteAsync(int clienteId);
    }
}
