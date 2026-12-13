using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace TiendaSegundaMano.Models;


public class Producto
{
    [JsonPropertyName("id")]
    public int Id { get; set; }

    [JsonPropertyName("titulo")]
    public string Titulo { get; set; } = string.Empty;

    [JsonPropertyName("descripcion")]
    public string Descripcion { get; set; } = string.Empty;

    [JsonPropertyName("precio")]
    public decimal Precio { get; set; }

    [JsonPropertyName("fecha_publicacion")]
    public DateTime FechaPublicacion { get; set; }

    [JsonPropertyName("admite_envio")]
    public bool AdmiteEnvio { get; set; }

    [JsonPropertyName("coste_envio")]
    public decimal? CosteEnvio { get; set; }

    [JsonPropertyName("categoria_id")]
    public int CategoriaId { get; set; }

    [JsonPropertyName("estado_producto_id")]
    public int EstadoProductoId { get; set; }

 
    [JsonIgnore]
    public string NombreCategoria { get; set; } = string.Empty;

    [JsonIgnore]
    public string NombreEstado { get; set; } = string.Empty;

    
    [JsonIgnore]
    public List<string> Imagenes { get; set; } = new();
}
