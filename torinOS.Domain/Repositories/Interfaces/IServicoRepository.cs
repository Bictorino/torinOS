using System.Collections.Generic;
using System.Data.Common;
using System.Threading.Tasks;
using torinOS.Entities;
using torinOS.Common;

namespace torinOS.Repositories.Interfaces
{
    public interface IServicoRepository
    {
        Task<Servico> BuscarPorIdAsync(int id);
        Task<IList<Servico>> ListarAtivosAsync();
        Task<PaginatedResult<Servico>> PesquisarAsync(string nome, bool? ativo, int pagina, int tamanhoPagina);
        Task InserirAsync(Servico servico, DbConnection conn, DbTransaction tx);
        Task AtualizarAsync(Servico servico, DbConnection conn, DbTransaction tx);
        Task DesativarAsync(int id, DbConnection conn, DbTransaction tx);
        Task AtivarAsync(int id, DbConnection conn, DbTransaction tx);
    }
}
