namespace torinOS.Entities
{
    public class Servico : ItemComercial
    {
        public Servico()
        {
            UnidadeMedida = "hora";
        }

        public override TipoItemComercial Tipo => TipoItemComercial.Servico;
    }
}
