using System;
using Avalonia.Collections;
using Avalonia.Media.Imaging;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Material.Icons;
using TiendaSegundaMano.Models;

namespace TiendaSegundaMano.ViewModels;

public partial class AltasViewModel : ViewModelBase
{
    //Campos del modelo Producto 
    [ObservableProperty] private string _tituloProducto = string.Empty;
    [ObservableProperty] private string _descripcion = string.Empty;
    [ObservableProperty] private decimal _precio;
    [ObservableProperty] private DateTimeOffset _fechaPublicacion = DateTimeOffset.Now;

    //Envío
    [ObservableProperty] private bool _admiteEnvio;
    [ObservableProperty] private decimal _costeEnvio;

    //Desplegable 1
    [ObservableProperty] private AvaloniaList<Categoria> _categorias = new();
    [ObservableProperty] private Categoria? _categoriaSeleccionada;

    //Desplegable 2
    [ObservableProperty] private AvaloniaList<EstadoProducto> _estadosProducto = new();
    [ObservableProperty] private EstadoProducto? _estadoSeleccionado;

    //Imágenes
    [ObservableProperty] private AvaloniaList<Bitmap> _imagenesSeleccionadas = new();
    [ObservableProperty] private bool _mostrarImagenes;

    //Validación
    [ObservableProperty] private string _mensajeError = string.Empty;
    [ObservableProperty] private bool _hayError;
    
    public AltasViewModel()
    {
        Titulo = "Subir producto";
        Icono = MaterialIconKind.PlusBox;
    }

    partial void OnImagenesSeleccionadasChanged(AvaloniaList<Bitmap> value)
    {
        MostrarImagenes = value.Count > 0;
    }

    [RelayCommand]
    public void SeleccionarImagenes()
    {
        
    }

    [RelayCommand]
    public void QuitarImagen(Bitmap imagen)
    {
        ImagenesSeleccionadas.Remove(imagen);
        MostrarImagenes = ImagenesSeleccionadas.Count > 0;
    }

    [RelayCommand]
    public void GuardarProducto()
    {
        
        if (string.IsNullOrWhiteSpace(TituloProducto))
        {
            MensajeError = "El título del producto es obligatorio.";
            HayError = true;
            return;
        }
        if (Precio <= 0)
        {
            MensajeError = "El precio debe ser mayor que cero.";
            HayError = true;
            return;
        }
        if (CategoriaSeleccionada == null)
        {
            MensajeError = "Debes seleccionar una categoría.";
            HayError = true;
            return;
        }
        if (EstadoSeleccionado == null)
        {
            MensajeError = "Debes seleccionar el estado del producto.";
            HayError = true;
            return;
        }

        HayError = false;
        MensajeError = string.Empty;

        
    }
}
