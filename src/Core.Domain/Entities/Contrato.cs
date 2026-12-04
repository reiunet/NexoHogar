using Core.Domain.Common;
using Core.Domain.Enums;

namespace Core.Domain.Entities;

public class Contrato : BaseEntity
{
    public string NumeroContrato { get; set; } = string.Empty;

    public DateTime FechaInicio { get; set; }

    public DateTime FechaFin { get; set; }

    public string Descripcion { get; set; } = string.Empty;

    public decimal Monto { get; set; }

    public EstadoContrato Estado { get; set; } = EstadoContrato.Pendiente;

    // Relación con Cliente
    public Guid ClienteId { get; set; }

    public Cliente Cliente { get; set; } = null!;
}