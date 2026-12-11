using Core.Domain.Common;
namespace Core.Domain.Entities;

public class Herramienta : BaseEntity
{
    public string Codigo { get; set; } = string.Empty;
    public string Nombre { get; set; } = string.Empty;
    public string Estado { get; set; } = "Disponible"; // Disponible, En Uso, Mantenimiento
}