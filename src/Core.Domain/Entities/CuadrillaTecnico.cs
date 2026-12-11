using Core.Domain.Common;
namespace Core.Domain.Entities;

public class CuadrillaTecnico
{
    public Guid CuadrillaId { get; set; }
    public Cuadrilla Cuadrilla { get; set; } = null!;
    
    public Guid TecnicoId { get; set; }
    public Tecnico Tecnico { get; set; } = null!;
}