using Core.Domain.Common;
namespace Core.Domain.Entities;

public class Cliente : BaseEntity
{
    public string Identificacion { get; set; } = string.Empty;
    public string Nombre { get; set; } = string.Empty;
    public string Direccion { get; set; } = string.Empty;
    public ICollection<Contrato> Contratos { get; set; } = new List<Contrato>();
}