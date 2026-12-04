namespace Core.Application.Services;

public class ScopedOperation
{
    public Guid OperationId { get; } = Guid.NewGuid();
}