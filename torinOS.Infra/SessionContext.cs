using torinOS.Entities;

namespace torinOS.Infra
{
    public static class SessionContext
    {
        public static Usuario UsuarioAtual { get; private set; }

        public static string NomeUsuario => UsuarioAtual?.Login ?? "sistema";

        public static bool IsLoggedIn => UsuarioAtual != null;

        public static void Login(Usuario usuario)
        {
            UsuarioAtual = usuario;
        }

        public static void Logout()
        {
            UsuarioAtual = null;
        }
    }
}
