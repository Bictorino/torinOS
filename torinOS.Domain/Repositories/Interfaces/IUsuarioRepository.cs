using System.Data.Common;
using System.Threading.Tasks;
using torinOS.Entities;
using torinOS.Common;

namespace torinOS.Repositories.Interfaces
{
    public interface IUsuarioRepository
    {
        Task<Usuario> BuscarPorIdAsync(int id);
        Task<Usuario> BuscarPorLoginAsync(string login);
        Task<bool> ExisteAlgumUsuarioAsync();
        Task<PaginatedResult<Usuario>> PesquisarAsync(string nome, string login, bool? ativo, int pagina, int tamanhoPagina);
        Task InserirAsync(Usuario usuario, DbConnection conn, DbTransaction tx);
        Task AtualizarAsync(Usuario usuario, DbConnection conn, DbTransaction tx);
        Task DesativarAsync(int id, DbConnection conn, DbTransaction tx);
        Task AtivarAsync(int id, DbConnection conn, DbTransaction tx);
    }
}
