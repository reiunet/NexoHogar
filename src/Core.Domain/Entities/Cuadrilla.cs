using Core.Domain.Common;
using Core.Domain.Enums;

namespace Core.Domain.Entities;

public class Cuadrilla : BaseEntity
{
    public string Nombre { get; set; } = string.Empty;

    public string Descripcion { get; set; } = string.Empty;

    public EspecialidadTecnica Especialidad { get; set; }

    public bool EstaActiva { get; set; } = true;
}