using Core.Domain.Common;
namespace Core.Domain.Entities;

public class Cuadrilla : BaseEntity
{
    public string Codigo { get; set; } = string.Empty;
    public string Responsable { get; set; } = string.Empty;
    public ICollection<CuadrillaTecnico> Tecnicos { get; set; } = new List<CuadrillaTecnico>();
}