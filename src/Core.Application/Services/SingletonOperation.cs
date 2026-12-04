namespace Core.Application.Services;

public class SingletonOperation
{
    public Guid OperationId { get; } = Guid.NewGuid();
}