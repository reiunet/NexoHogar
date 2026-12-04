using Core.Domain.Common;
namespace Core.Domain.Entities;

public class OrdenServicio : BaseEntity
{
    public string NumeroOrden { get; set; } = string.Empty;
    public DateTime FechaInicioProgramada { get; set; }
    public DateTime FechaFinProgramada { get; set; }
    public string Estado { get; set; } = "Pendiente";

    public Guid ContratoId { get; set; }
    public Contrato Contrato { get; set; } = null!;

    public Guid? CuadrillaId { get; set; }
    public Cuadrilla? Cuadrilla { get; set; }
}