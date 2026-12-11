namespace Core.Domain.Exceptions;

public class ContratoVencidoException : Exception
{
    public ContratoVencidoException(string message) : base(message) { }
}