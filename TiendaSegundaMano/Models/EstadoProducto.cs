using System.Text.Json.Serialization;

namespace TiendaSegundaMano.Models;


public class EstadoProducto
{
    [JsonPropertyName("id")]
    public int Id { get; set; }

    [JsonPropertyName("nombre")]
    public string Nombre { get; set; } = string.Empty;
}
