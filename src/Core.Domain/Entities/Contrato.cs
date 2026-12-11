using Core.Domain.Common;
namespace Core.Domain.Entities;

public class Contrato : BaseEntity
{
    public string NumeroContrato { get; set; } = string.Empty;
    public decimal BudgetAmount { get; set; }
    
    public Guid ClienteId { get; set; }
    public Cliente Cliente { get; set; } = null!;
    
    public DateTime FechaInicio { get; set; }
    public DateTime FechaFin { get; set; }
}