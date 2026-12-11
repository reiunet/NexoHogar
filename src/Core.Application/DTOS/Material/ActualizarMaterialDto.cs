
namespace Core.Application.DTOs.Material;

public class ActualizarMaterialDto
{
    public string Codigo { get; set; } = string.Empty;

    public string Nombre { get; set; } = string.Empty;

    public int Stock { get; set; }

    public decimal PrecioUnitario { get; set; }
}
