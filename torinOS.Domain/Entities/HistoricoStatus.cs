using System;

namespace torinOS.Entities
{
    public class HistoricoStatus
    {
        public int Id { get; set; }
        public int OrdemServicoId { get; set; }
        public string StatusAnterior { get; set; }
        public string StatusNovo { get; set; }
        public DateTime DataHora { get; set; } = DateTime.Now;
        public string Usuario { get; set; }
    }
}
