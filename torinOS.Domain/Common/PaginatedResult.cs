using System;
using System.Collections.Generic;

namespace torinOS.Common
{
    public class PaginatedResult<T>
    {
        public IList<T> Items { get; set; } = new List<T>();
        public int Total { get; set; }

        public int TotalPaginas(int tamanhoPagina) =>
            tamanhoPagina <= 0 ? 1 : (int)Math.Ceiling((double)Total / tamanhoPagina);
    }
}
