using System;
using System.Collections.Generic;
using System.Linq;

namespace torinOS.Entities
{
    public class OrdemServico
    {
        public int Id { get; set; }
        public int ClienteId { get; set; }
        public string ClienteNome { get; set; }
        public DateTime DataAbertura { get; set; } = DateTime.Now;
        public DateTime? DataConclusao { get; set; }
        public StatusOS Status { get; set; } = StatusOS.Aberta;
        public string Observacao { get; set; }
        public decimal ValorTotal { get; set; }
        public int Versao { get; set; } = 1;

        public List<ItemOrdemServico> Itens { get; set; } = new List<ItemOrdemServico>();

        public void RecalcularTotal() =>
            ValorTotal = Itens.Sum(i => i.ValorTotalItem);

        public bool PodeEditarItens =>
            Status != StatusOS.Concluida && Status != StatusOS.Cancelada;

        public StatusOS[] TransicoesValidas()
        {
            switch (Status)
            {
                case StatusOS.Aberta:      return new[] { StatusOS.EmAndamento, StatusOS.Cancelada };
                case StatusOS.EmAndamento: return new[] { StatusOS.Concluida, StatusOS.Cancelada };
                default:                   return new StatusOS[0];
            }
        }

        public string StatusDisplay => Status.ToString();
        public string ValorTotalDisplay => ValorTotal.ToString("C2");
        public string DataAberturaDisplay => DataAbertura.ToString("dd/MM/yyyy");
        public string DataConclusaoDisplay => DataConclusao?.ToString("dd/MM/yyyy") ?? "-";
    }
}
