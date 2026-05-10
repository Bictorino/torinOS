using System.Collections.Generic;
using System.Data.Common;
using System.Threading.Tasks;
using torinOS.Entities;
using torinOS.Common;

namespace torinOS.Repositories.Interfaces
{
    public interface IClienteRepository
    {
        Task<Cliente> BuscarPorIdAsync(int id);
        Task<IList<Cliente>> ListarAtivosAsync();
        Task<PaginatedResult<Cliente>> PesquisarAsync(string nome, string documento, bool? ativo, int pagina, int tamanhoPagina);
        Task InserirAsync(Cliente cliente, DbConnection conn, DbTransaction tx);
        Task AtualizarAsync(Cliente cliente, DbConnection conn, DbTransaction tx);
        Task DesativarAsync(int id, DbConnection conn, DbTransaction tx);
        Task AtivarAsync(int id, DbConnection conn, DbTransaction tx);
        Task<bool> ExisteOsVinculadaAsync(int clienteId);
    }
}
