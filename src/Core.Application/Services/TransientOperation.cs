namespace Core.Application.Services;

public class TransientOperation
{
    public Guid OperationId { get; } = Guid.NewGuid();
}