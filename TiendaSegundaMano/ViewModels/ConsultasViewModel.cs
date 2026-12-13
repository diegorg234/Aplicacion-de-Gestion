using System;
using System.Threading.Tasks;
using Avalonia.Collections;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Material.Icons;
using TiendaSegundaMano.Models;
using TiendaSegundaMano.Services;

namespace TiendaSegundaMano.ViewModels;

public partial class ConsultasViewModel : ViewModelBase
{
    private N8NService _n8nService = new();
    private AvaloniaList<Producto> _todosLosProductos = new();

    // Búsqueda y listado
    [ObservableProperty] private string _textoBusqueda = "";
    [ObservableProperty] private AvaloniaList<Categoria> _listaCategorias = new();
    [ObservableProperty] private Categoria? _filtroSeleccionado;
    [ObservableProperty] private AvaloniaList<Producto> _productosFiltrados = new();
    [ObservableProperty] private Producto? _productoSeleccionado;
    [ObservableProperty] private bool _haySeleccion;
    [ObservableProperty] private bool _sinResultados;

    // Carga y mensajes
    [ObservableProperty] private bool _estaCargando;
    [ObservableProperty] private string _mensajeError = "";
    [ObservableProperty] private bool _hayError;
    [ObservableProperty] private string _mensajeExito = "";
    [ObservableProperty] private bool _hayExito;

    // Modal de modificar
    [ObservableProperty] private bool _mostrarModalModificar;
    [ObservableProperty] private AvaloniaList<Categoria> _categoriasEdicion = new();
    [ObservableProperty] private AvaloniaList<EstadoProducto> _estadosEdicion = new();
    [ObservableProperty] private string _editTitulo = "";
    [ObservableProperty] private string _editDescripcion = "";
    [ObservableProperty] private decimal _editPrecio;
    [ObservableProperty] private DateTimeOffset _editFechaPublicacion = DateTimeOffset.Now;
    [ObservableProperty] private bool _editAdmiteEnvio;
    [ObservableProperty] private decimal _editCosteEnvio;
    [ObservableProperty] private Categoria? _editCategoriaSeleccionada;
    [ObservableProperty] private EstadoProducto? _editEstadoSeleccionado;
    [ObservableProperty] private string _editMensajeError = "";
    [ObservableProperty] private bool _editHayError;

    // Modal de eliminar
    [ObservableProperty] private bool _mostrarModalEliminar;
    [ObservableProperty] private string _mensajeConfirmacionEliminar = "";

    public ConsultasViewModel()
    {
        Titulo = "Explorar";
        Icono = MaterialIconKind.Magnify;
        RecargarDatosAsync();
    }

    partial void OnProductoSeleccionadoChanged(Producto? value)
    {
        HaySeleccion = value != null;
    }

    partial void OnFiltroSeleccionadoChanged(Categoria? value)
    {
        AplicarFiltros();
    }

    partial void OnEditAdmiteEnvioChanged(bool value)
    {
        if (!value)
        {
            EditCosteEnvio = 0;
        }
    }

    [RelayCommand]
    public async Task RecargarDatosAsync()
    {
        EstaCargando = true;
        HayError = false;
        HayExito = false;

        try
        {
            var categorias = await _n8nService.ObtenerCategorias();
            var estados = await _n8nService.ObtenerEstados();
            var productos = await _n8nService.ObtenerProductos();

            foreach (var p in productos)
            {
                p.NombreCategoria = BuscarNombreCategoria(categorias, p.CategoriaId);
                p.NombreEstado = BuscarNombreEstado(estados, p.EstadoProductoId);
            }

            _todosLosProductos = productos;
            CategoriasEdicion = categorias;
            EstadosEdicion = estados;

            var categoriasFiltro = new AvaloniaList<Categoria>();
            categoriasFiltro.Add(new Categoria { Id = 0, Nombre = "Todas las categorías" });
            categoriasFiltro.AddRange(categorias);

            ListaCategorias = categoriasFiltro;
            FiltroSeleccionado = ListaCategorias[0];
        }
        catch (Exception ex)
        {
            MensajeError = "No se pudieron cargar los productos.";
            HayError = true;
            Console.Error.WriteLine("Error: {0}", ex.ToString());
        }

        EstaCargando = false;
    }

    [RelayCommand]
    public void Buscar()
    {
        AplicarFiltros();
    }

    [RelayCommand]
    public void LimpiarFiltros()
    {
        TextoBusqueda = "";
        if (ListaCategorias.Count > 0)
        {
            FiltroSeleccionado = ListaCategorias[0];
        }
        AplicarFiltros();
    }

    private void AplicarFiltros()
    {
        var resultado = new AvaloniaList<Producto>();
        string texto = TextoBusqueda.Trim().ToLower();
        int categoriaId = 0;

        if (FiltroSeleccionado != null)
        {
            categoriaId = FiltroSeleccionado.Id;
        }

        foreach (var p in _todosLosProductos)
        {
            string titulo = "";
            if (p.Titulo != null) titulo = p.Titulo.ToLower();

            string descripcion = "";
            if (p.Descripcion != null) descripcion = p.Descripcion.ToLower();

            bool coincideTexto = texto == "" || titulo.Contains(texto) || descripcion.Contains(texto);
            bool coincideCategoria = categoriaId == 0 || p.CategoriaId == categoriaId;

            if (coincideTexto && coincideCategoria)
            {
                resultado.Add(p);
            }
        }

        ProductosFiltrados = resultado;
        SinResultados = ProductosFiltrados.Count == 0;
        ProductoSeleccionado = null;
    }

    [RelayCommand]
    public void ModificarProducto()
    {
        if (ProductoSeleccionado == null)
        {
            return;
        }

        HayError = false;
        HayExito = false;
        EditHayError = false;

        EditTitulo = ProductoSeleccionado.Titulo;
        EditDescripcion = ProductoSeleccionado.Descripcion;
        EditPrecio = ProductoSeleccionado.Precio;
        EditAdmiteEnvio = ProductoSeleccionado.AdmiteEnvio;
        EditCosteEnvio = (decimal)ProductoSeleccionado.CosteEnvio;

        if (ProductoSeleccionado.FechaPublicacion.Year > 1900)
        {
            EditFechaPublicacion = new DateTimeOffset(ProductoSeleccionado.FechaPublicacion);
        }
        else
        {
            EditFechaPublicacion = DateTimeOffset.Now;
        }

        EditCategoriaSeleccionada = null;
        foreach (var c in CategoriasEdicion)
        {
            if (c.Id == ProductoSeleccionado.CategoriaId)
            {
                EditCategoriaSeleccionada = c;
                break;
            }
        }

        EditEstadoSeleccionado = null;
        foreach (var e in EstadosEdicion)
        {
            if (e.Id == ProductoSeleccionado.EstadoProductoId)
            {
                EditEstadoSeleccionado = e;
                break;
            }
        }

        MostrarModalModificar = true;
    }

    [RelayCommand]
    public void CancelarModificar()
    {
        MostrarModalModificar = false;
    }

    [RelayCommand]
    public async Task ConfirmarModificar()
    {
        if (ProductoSeleccionado == null)
        {
            return;
        }

        EditHayError = false;

        if (string.IsNullOrWhiteSpace(EditTitulo) || string.IsNullOrWhiteSpace(EditDescripcion))
        {
            EditMensajeError = "El título y la descripción son obligatorios.";
            EditHayError = true;
            return;
        }

        if (EditPrecio <= 0 || EditCategoriaSeleccionada == null || EditEstadoSeleccionado == null)
        {
            EditMensajeError = "Revisa el precio, la categoría y el estado.";
            EditHayError = true;
            return;
        }

        if (EditAdmiteEnvio && EditCosteEnvio < 0)
        {
            EditMensajeError = "El coste de envío no puede ser negativo.";
            EditHayError = true;
            return;
        }

        try
        {
            var producto = new Producto
            {
                Id = ProductoSeleccionado.Id,
                Titulo = EditTitulo.Trim(),
                Descripcion = EditDescripcion.Trim(),
                Precio = EditPrecio,
                FechaPublicacion = EditFechaPublicacion.DateTime,
                AdmiteEnvio = EditAdmiteEnvio,
                CosteEnvio = EditCosteEnvio,
                CategoriaId = EditCategoriaSeleccionada.Id,
                EstadoProductoId = EditEstadoSeleccionado.Id
            };

            await _n8nService.ModificarProducto(producto);
            MostrarModalModificar = false;
            await RecargarDatosAsync();

            MensajeExito = "Producto modificado correctamente.";
            HayExito = true;
        }
        catch (Exception)
        {
            EditMensajeError = "Error al modificar el producto.";
            EditHayError = true;
        }
    }

    [RelayCommand]
    public void EliminarProducto()
    {
        if (ProductoSeleccionado == null)
        {
            return;
        }

        HayError = false;
        HayExito = false;
        MensajeConfirmacionEliminar = "¿Seguro que quieres eliminar '" + ProductoSeleccionado.Titulo + "'?";
        MostrarModalEliminar = true;
    }

    [RelayCommand]
    public void CancelarEliminar()
    {
        MostrarModalEliminar = false;
    }

    [RelayCommand]
    public async Task ConfirmarEliminar()
    {
        if (ProductoSeleccionado == null)
        {
            return;
        }

        try
        {
            await _n8nService.EliminarProducto(ProductoSeleccionado.Id);
            MostrarModalEliminar = false;
            await RecargarDatosAsync();

            MensajeExito = "Producto eliminado correctamente.";
            HayExito = true;
        }
        catch (Exception)
        {
            MostrarModalEliminar = false;
            MensajeError = "Error al eliminar el producto.";
            HayError = true;
        }
    }

    private string BuscarNombreCategoria(AvaloniaList<Categoria> categorias, int id)
    {
        foreach (var c in categorias)
        {
            if (c.Id == id)
            {
                return c.Nombre;
            }
        }
        return "Sin categoría";
    }

    private string BuscarNombreEstado(AvaloniaList<EstadoProducto> estados, int id)
    {
        foreach (var e in estados)
        {
            if (e.Id == id)
            {
                return e.Nombre;
            }
        }
        return "Sin estado";
    }
}