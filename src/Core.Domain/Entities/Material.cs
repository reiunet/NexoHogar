using Core.Domain.Common;
namespace Core.Domain.Entities;

public class Material : BaseEntity
{
    public string Codigo { get; set; } = string.Empty;
    public string Nombre { get; set; } = string.Empty;
    public int Stock { get; set; }
    public decimal PrecioUnitario { get; set; }
    
    public ICollection<ConsumoOrden> Consumos { get; set; } = new List<ConsumoOrden>();
}