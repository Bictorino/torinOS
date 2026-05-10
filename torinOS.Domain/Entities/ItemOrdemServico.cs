namespace torinOS.Entities
{
    public class ItemOrdemServico
    {
        public int Id { get; set; }
        public int OrdemServicoId { get; set; }
        public int? ServicoId { get; set; }
        public int? ProdutoId { get; set; }
        public TipoItemComercial TipoItem { get; set; } = TipoItemComercial.Servico;
        public string ItemNome { get; set; }
        public int Quantidade { get; set; }
        public decimal ValorUnitario { get; set; }
        public decimal PercentualImpostoAplicado { get; set; }
        public decimal ValorTotalItem { get; set; }

        public void Calcular()
        {
            var subtotal = Quantidade * ValorUnitario;
            var imposto = subtotal * (PercentualImpostoAplicado / 100m);
            ValorTotalItem = subtotal + imposto;
        }

        public int ItemComercialId => ServicoId ?? ProdutoId ?? 0;

        public string ValorUnitarioDisplay => ValorUnitario.ToString("C2");
        public string ValorTotalItemDisplay => ValorTotalItem.ToString("C2");
        public string PercentualDisplay => PercentualImpostoAplicado.ToString("0.##") + "%";
    }
}
