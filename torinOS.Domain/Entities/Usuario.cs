namespace torinOS.Entities
{
    public class Usuario
    {
        public int Id { get; set; }
        public string Nome { get; set; }
        public string Login { get; set; }
        public string SenhaHash { get; set; }
        public bool IsAdmin { get; set; }
        public bool Ativo { get; set; } = true;

        public string AdminDisplay => IsAdmin ? "Sim" : "Não";
        public string AtivoDisplay => Ativo ? "Sim" : "Não";
    }
}
