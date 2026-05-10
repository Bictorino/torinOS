namespace torinOS.Entities
{

    public class Produto : ItemComercial
    {
        public Produto()
        {
            UnidadeMedida = "un";
        }

        public override TipoItemComercial Tipo => TipoItemComercial.Produto;

        public int QuantidadeEstoque { get; set; }

        public string EstoqueDisplay => $"{QuantidadeEstoque} {UnidadeMedida ?? "un"}";
    }
}
