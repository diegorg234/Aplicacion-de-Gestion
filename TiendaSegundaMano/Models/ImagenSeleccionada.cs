using Avalonia.Media.Imaging;
using Avalonia.Platform.Storage;

namespace TiendaSegundaMano.Models;

public class ImagenSeleccionada
{
    public IStorageFile Archivo { get; set; }
    public Bitmap Miniatura { get; set; }
    public string Nombre => Archivo.Name;
}