using Avalonia.Collections;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Material.Icons;
using TiendaSegundaMano.Models;

namespace TiendaSegundaMano.ViewModels;

public partial class ConsultasViewModel : ViewModelBase
{
    //Búsqueda y filtros
    [ObservableProperty] private string _textoBusqueda = string.Empty;

    [ObservableProperty] private AvaloniaList<Categoria> _listaCategorias = new();
    [ObservableProperty] private Categoria? _filtroSeleccionado;

    //Resultados
    [ObservableProperty] private AvaloniaList<Producto> _listaProductos = new();
    [ObservableProperty] private Producto? _productoSeleccionado;
    [ObservableProperty] private bool _haySeleccion;

  
    public ConsultasViewModel()
    {
        Titulo = "Explorar";
        Icono = MaterialIconKind.Magnify;
    }

    partial void OnProductoSeleccionadoChanged(Producto? value)
    {
        HaySeleccion = value != null;
    }

    [RelayCommand]
    public void Buscar()
    {
       
    }

    [RelayCommand]
    public void LimpiarFiltros()
    {
        TextoBusqueda = string.Empty;
        FiltroSeleccionado = null;
    }

    [RelayCommand]
    public void ModificarProducto()
    {
       
    }

    [RelayCommand]
    public void EliminarProducto()
    {
       
    }
}
