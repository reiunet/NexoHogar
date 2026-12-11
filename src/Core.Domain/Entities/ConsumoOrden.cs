using Core.Domain.Common;
namespace Core.Domain.Entities;

public class ConsumoOrden : BaseEntity
{
    public Guid OrdenServicioId { get; set; }
    public OrdenServicio OrdenServicio { get; set; } = null!;

    public Guid MaterialId { get; set; }
    public Material Material { get; set; } = null!;

    public int Cantidad { get; set; }
    public decimal Subtotal { get; set; }
}