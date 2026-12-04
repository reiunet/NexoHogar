using Core.Domain.Common;

namespace Core.Domain.Entities;

public class Cliente : BaseEntity
{
    public string Rif { get; set; } = string.Empty;
    public string Nombre { get; set; } = string.Empty;
    
    // Relación conceptual: Un cliente tiene muchos contratos
    public ICollection<Contrato> Contratos { get; set; } = new List<Contrato>();
}