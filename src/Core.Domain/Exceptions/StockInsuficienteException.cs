namespace Core.Domain.Exceptions;

public class StockInsuficienteException : Exception
{
    public StockInsuficienteException(string message) : base(message) { }
}