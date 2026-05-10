using System.Data.Common;
using System.Threading.Tasks;

namespace torinOS.Repositories.Interfaces
{
    public interface IAuditoriaRepository
    {
        Task RegistrarAsync(
            string entidade, int idRegistro, string operacao,
            string usuario, object snapshot,
            DbConnection conn, DbTransaction tx);
    }
}
