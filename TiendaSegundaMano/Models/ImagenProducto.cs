using Avalonia.Media.Imaging;

namespace TiendaSegundaMano.Models;

public class ImagenProducto
{
    public string NombreArchivo { get; set; } = string.Empty;
    public Bitmap? Imagen { get; set; }
}