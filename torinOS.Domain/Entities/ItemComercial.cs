namespace torinOS.Entities
{
    public abstract class ItemComercial
    {
        public int Id { get; set; }
        public string Nome { get; set; }
        public string Descricao { get; set; }
        public string CodigoInterno { get; set; }
        public decimal ValorBase { get; set; }
        public decimal PercentualImposto { get; set; }
        public string UnidadeMedida { get; set; }
        public bool Ativo { get; set; } = true;

        public abstract TipoItemComercial Tipo { get; }

        public string AtivoDisplay => Ativo ? "Sim" : "Não";
        public string ValorBaseDisplay => ValorBase.ToString("C2");
        public string PercentualImpostoDisplay => PercentualImposto.ToString("0.##") + "%";
        public string TipoDisplay => Tipo == TipoItemComercial.Servico ? "Serviço" : "Produto";

        public override string ToString() => Nome;
    }
}
