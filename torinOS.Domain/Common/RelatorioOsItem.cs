using System;

namespace torinOS.Common
{
    public class RelatorioOsItem
    {
        public int      OsId          { get; set; }
        public string   ClienteNome   { get; set; }
        public DateTime DataAbertura  { get; set; }
        public string   Status        { get; set; }
        public decimal  ValorTotal    { get; set; }
        public decimal  TotalImpostos { get; set; }

        public string DataAberturaDisplay  => DataAbertura.ToString("dd/MM/yyyy");
        public string ValorTotalDisplay    => ValorTotal.ToString("C2");
        public string TotalImpostosDisplay => TotalImpostos.ToString("C2");
    }
}
