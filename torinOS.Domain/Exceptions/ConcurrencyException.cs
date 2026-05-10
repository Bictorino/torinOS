using System;

namespace torinOS.Exceptions
{
    public class ConcurrencyException : Exception
    {
        public ConcurrencyException()
            : base("Este registro foi alterado por outro usuário. Recarregue e tente novamente.") { }
    }
}
