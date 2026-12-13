
namespace Core.Application.DTOs.Herramienta;

public class ActualizarHerramientaDto
{
    public string Codigo { get; set; } = string.Empty;

    public string Nombre { get; set; } = string.Empty;

    public string Estado { get; set; } = "Disponible";
}
