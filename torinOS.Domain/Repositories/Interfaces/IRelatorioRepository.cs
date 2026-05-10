using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using torinOS.Common;

namespace torinOS.Repositories.Interfaces
{
    public interface IRelatorioRepository
    {
        Task<List<RelatorioOsItem>> BuscarAsync(
            DateTime? de,
            DateTime? ate,
            int?      clienteId,
            string    status);
    }
}
