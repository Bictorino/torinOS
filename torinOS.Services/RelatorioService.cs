using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using torinOS.Common;
using torinOS.Exceptions;
using torinOS.Repositories;
using torinOS.Repositories.Interfaces;

namespace torinOS.Services
{
    public class RelatorioService
    {
        private readonly IRelatorioRepository _repo;

        public RelatorioService()
        {
            _repo = new RelatorioRepository();
        }

        public async Task<List<RelatorioOsItem>> BuscarAsync(
            DateTime? de,
            DateTime? ate,
            int?      clienteId,
            string    status)
        {
            if (de.HasValue && ate.HasValue && de.Value > ate.Value)
                throw new BusinessException("A data inicial não pode ser maior que a data final.");

            return await _repo.BuscarAsync(de, ate, clienteId, status);
        }
    }
}
