using Core.Domain.Common;
using Core.Domain.Enums;

namespace Core.Domain.Entities;

public class OrdenServicio : BaseEntity
{
    public string NumeroOrden { get; set; } = string.Empty;

    public DateTime FechaSolicitud { get; set; } = DateTime.UtcNow;

    public DateTime FechaProgramada { get; set; }

    public string Descripcion { get; set; } = string.Empty;

    public PrioridadOrden Prioridad { get; set; } = PrioridadOrden.Media;

    public EstadoOrden Estado { get; set; } = EstadoOrden.Pendiente;

    // Relación con Contrato
    public Guid ContratoId { get; set; }

    public Contrato Contrato { get; set; } = null!;

    // Relación con Cuadrilla
    public Guid? CuadrillaId { get; set; }

    public Cuadrilla? Cuadrilla { get; set; }
}