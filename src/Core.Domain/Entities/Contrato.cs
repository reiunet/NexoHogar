using Core.Domain.Common;

namespace Core.Domain.Entities;

public class Contrato : BaseEntity
{
    public string NumeroContrato { get; set; } = string.Empty;
    public decimal BudgetAmount { get; set; }
    
    // Llave foránea y relación conceptual
    public Guid ClienteId { get; set; }
    public Cliente Cliente { get; set; } = null!;
}