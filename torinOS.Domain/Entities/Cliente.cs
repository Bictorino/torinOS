using System;

namespace torinOS.Entities
{
    public class Cliente
    {
        public int Id { get; set; }
        public string Nome { get; set; }
        public string Documento { get; set; }
        public TipoPessoa Tipo { get; set; }
        public string Email { get; set; }
        public string Telefone { get; set; }
        public DateTime DataCadastro { get; set; } = DateTime.Now;
        public bool Ativo { get; set; } = true;

        public string TipoDisplay => Tipo == TipoPessoa.Fisica ? "Pessoa Física" : "Pessoa Jurídica";
        public string AtivoDisplay => Ativo ? "Sim" : "Não";
        public string DataCadastroDisplay => DataCadastro.ToString("dd/MM/yyyy");

        public override string ToString() => Nome;
    }
}
