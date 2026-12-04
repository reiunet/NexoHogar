using Core.Domain.Common;
using Core.Domain.Enums;

namespace Core.Domain.Entities;

public class Tecnico : BaseEntity
{
    public string Nombre { get; set; } = string.Empty;

    public string Apellidos { get; set; } = string.Empty;

    public string DocumentoIdentidad { get; set; } = string.Empty;

    public string Email { get; set; } = string.Empty;

    public string Telefono { get; set; } = string.Empty;

    public EspecialidadTecnica Especialidad { get; set; }

    public DateTime FechaContratacion { get; set; }

    public bool EstaActivo { get; set; } = true;
}