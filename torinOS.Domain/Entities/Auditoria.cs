using System;

namespace torinOS.Entities
{
    public class Auditoria
    {
        public int Id { get; set; }
        public string Entidade { get; set; }
        public int IdRegistro { get; set; }
        public string Operacao { get; set; }
        public DateTime DataHora { get; set; } = DateTime.Now;
        public string Usuario { get; set; }
        public string SnapshotJson { get; set; }
    }
}
