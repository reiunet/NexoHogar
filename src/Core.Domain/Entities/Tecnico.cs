using Core.Domain.Common;
namespace Core.Domain.Entities;

public class Tecnico : BaseEntity
{
    public string Codigo { get; set; } = string.Empty;
    public string Nombre { get; set; } = string.Empty;
    public string Especialidad { get; set; } = string.Empty;
}