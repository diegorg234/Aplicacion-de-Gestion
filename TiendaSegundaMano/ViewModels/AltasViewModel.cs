using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Avalonia.Collections;
using Avalonia.Controls;
using Avalonia.Media.Imaging;
using Avalonia.Platform.Storage;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using ControlAlmacen.Services;
using Material.Icons;
using TiendaSegundaMano.Models;
using TiendaSegundaMano.Services;

namespace TiendaSegundaMano.ViewModels;

public partial class AltasViewModel : ViewModelBase
{
    private FilePickerService _filePickerService = new();
    private N8NService _n8nService = new();
    private readonly List<IStorageFile> _archivosSeleccionados = new();

    [ObservableProperty] private string _tituloProducto = string.Empty;
    [ObservableProperty] private string _descripcion = string.Empty;
    [ObservableProperty] private decimal _precio;
    [ObservableProperty] private DateTimeOffset _fechaPublicacion = DateTimeOffset.Now;

    [ObservableProperty] private bool _admiteEnvio;
    [ObservableProperty] private decimal _costeEnvio;

    [ObservableProperty] private AvaloniaList<Categoria> _categorias = new();
    [ObservableProperty] private Categoria? _categoriaSeleccionada;
    [ObservableProperty] private bool _mostrarNuevaCategoria;
    [ObservableProperty] private string _nuevaCategoriaNombre = string.Empty;
    [ObservableProperty] private string _nuevaCategoriaDescripcion = string.Empty;

    [ObservableProperty] private AvaloniaList<EstadoProducto> _estadosProducto = new();
    [ObservableProperty] private EstadoProducto? _estadoSeleccionado;
    [ObservableProperty] private bool _mostrarNuevoEstado;
    [ObservableProperty] private string _nuevoEstadoNombre = string.Empty;

    [ObservableProperty] private AvaloniaList<Bitmap> _imagenesSeleccionadas = new();
    [ObservableProperty] private bool _mostrarImagenes;
    
    [ObservableProperty] private bool _mostrarImagen;
    [ObservableProperty] private Bitmap? _imagen;

    [ObservableProperty] private bool _estaCargando;
    [ObservableProperty] private string _mensajeError = string.Empty;
    [ObservableProperty] private bool _hayError;
    [ObservableProperty] private string _mensajeExito = string.Empty;
    [ObservableProperty] private bool _hayExito;

    public AltasViewModel()
    {
        Titulo = "Subir producto";
        Icono = MaterialIconKind.PlusBox;

        if (!Design.IsDesignMode)
        {
            _ = CargarDesplegables();
        }
    }

    partial void OnAdmiteEnvioChanged(bool value)
    {
        if (!value)
            CosteEnvio = 0;
    }

    private async Task CargarDesplegables()
    {
        EstaCargando = true;
        HayError = false;

        try
        {
            Categorias = await _n8nService.ObtenerCategorias();
            EstadosProducto = await _n8nService.ObtenerEstados();
        }
        catch (Exception)
        {
            MostrarError("No se pudieron cargar las categorías y estados.");
        }
        finally
        {
            EstaCargando = false;
        }
    }

    [RelayCommand]
    public async Task SeleccionarImagenes()
    {
        var archivos = await _filePickerService.SeleccionaImagenes();
        if (archivos == null || archivos.Count == 0)
        {
            return;
        }

        foreach (var archivo in archivos)
        {
            _archivosSeleccionados.Add(archivo);

            await using var stream = await archivo.OpenReadAsync();
            ImagenesSeleccionadas.Add(new Bitmap(stream));
        }

        MostrarImagenes = ImagenesSeleccionadas.Count > 0;
    }

    [RelayCommand]
    public void QuitarImagen(Bitmap imagen)
    {
        int indice = ImagenesSeleccionadas.IndexOf(imagen);
        if (indice >= 0)
        {
            ImagenesSeleccionadas.RemoveAt(indice);
            _archivosSeleccionados.RemoveAt(indice);
        }

        MostrarImagenes = ImagenesSeleccionadas.Count > 0;
    }

    [RelayCommand]
    public void AlternarNuevaCategoria()
    {
        MostrarNuevaCategoria = !MostrarNuevaCategoria;
        if (!MostrarNuevaCategoria)
        {
            NuevaCategoriaNombre = string.Empty;
            NuevaCategoriaDescripcion = string.Empty;
        }
    }

    [RelayCommand]
    public async Task GuardarNuevaCategoria()
    {
        HayError = false;
        HayExito = false;

        if (string.IsNullOrWhiteSpace(NuevaCategoriaNombre))
        {
            MostrarError("El nombre de la categoría es obligatorio.");
            return;
        }

        EstaCargando = true;
        try
        {
            var nueva = new Categoria
            {
                Nombre = NuevaCategoriaNombre.Trim(),
                Descripcion = NuevaCategoriaDescripcion.Trim()
            };

            var creada = await _n8nService.CrearCategoria(nueva);
            Categorias = await _n8nService.ObtenerCategorias();

            if (creada != null)
                CategoriaSeleccionada = Categorias.FirstOrDefault(c => c.Id == creada.Id);

            NuevaCategoriaNombre = string.Empty;
            NuevaCategoriaDescripcion = string.Empty;
            MostrarNuevaCategoria = false;

            MostrarExito("Categoría creada correctamente.");
        }
        catch (Exception)
        {
            MostrarError("Error al crear la categoría.");
        }
        finally
        {
            EstaCargando = false;
        }
    }

    [RelayCommand]
    public void AlternarNuevoEstado()
    {
        MostrarNuevoEstado = !MostrarNuevoEstado;
        if (!MostrarNuevoEstado)
            NuevoEstadoNombre = string.Empty;
    }

    [RelayCommand]
    public async Task GuardarNuevoEstado()
    {
        HayError = false;
        HayExito = false;

        if (string.IsNullOrWhiteSpace(NuevoEstadoNombre))
        {
            MostrarError("El nombre del estado es obligatorio.");
            return;
        }

        EstaCargando = true;
        try
        {
            var nuevo = new EstadoProducto
            {
                Nombre = NuevoEstadoNombre.Trim()
            };

            var creado = await _n8nService.CrearEstado(nuevo);
            EstadosProducto = await _n8nService.ObtenerEstados();

            if (creado != null)
                EstadoSeleccionado = EstadosProducto.FirstOrDefault(e => e.Id == creado.Id);

            NuevoEstadoNombre = string.Empty;
            MostrarNuevoEstado = false;

            MostrarExito("Estado creado correctamente.");
        }
        catch (Exception)
        {
            MostrarError("Error al crear el estado.");
        }
        finally
        {
            EstaCargando = false;
        }
    }

    [RelayCommand]
    public async Task GuardarProducto()
    {
        HayError = false;
        HayExito = false;

        if (string.IsNullOrWhiteSpace(TituloProducto))
        {
            MostrarError("El título es obligatorio.");
            return;
        }

        if (string.IsNullOrWhiteSpace(Descripcion))
        {
            MostrarError("La descripción es obligatoria.");
            return;
        }

        if (Precio <= 0)
        {
            MostrarError("El precio debe ser mayor que 0.");
            return;
        }

        if (CategoriaSeleccionada == null)
        {
            MostrarError("Selecciona una categoría.");
            return;
        }

        if (EstadoSeleccionado == null)
        {
            MostrarError("Selecciona un estado.");
            return;
        }

        if (AdmiteEnvio && CosteEnvio < 0)
        {
            MostrarError("El coste de envío no puede ser negativo.");
            return;
        }

        EstaCargando = true;
        try
        {
            var producto = new Producto
            {
                Titulo = TituloProducto.Trim(),
                Descripcion = Descripcion.Trim(),
                Precio = Precio,
                FechaPublicacion = FechaPublicacion.DateTime,
                AdmiteEnvio = AdmiteEnvio,
                CosteEnvio = AdmiteEnvio ? CosteEnvio : 0,
                CategoriaId = CategoriaSeleccionada.Id,
                EstadoProductoId = EstadoSeleccionado.Id
            };

            var productoCreado = await _n8nService.CrearProducto(producto);

            if (productoCreado != null && _archivosSeleccionados.Count > 0)
            {
                foreach (var archivo in _archivosSeleccionados)
                {
                    await _n8nService.SubirImagenProducto(productoCreado.Id, archivo);
                }
            }

            LimpiarFormulario();
            MostrarExito("Producto publicado correctamente.");
        }
        catch (Exception)
        {
            MostrarError("Error al guardar el producto.");
        }
        finally
        {
            EstaCargando = false;
        }
    }

    private void LimpiarFormulario()
    {
        TituloProducto = string.Empty;
        Descripcion = string.Empty;
        Precio = 0;
        FechaPublicacion = DateTimeOffset.Now;
        AdmiteEnvio = false;
        CosteEnvio = 0;
        CategoriaSeleccionada = null;
        EstadoSeleccionado = null;
        ImagenesSeleccionadas.Clear();
        _archivosSeleccionados.Clear();
        MostrarImagenes = false;
    }

    private void MostrarError(string mensaje)
    {
        HayExito = false;
        MensajeError = mensaje;
        HayError = true;
    }

    private void MostrarExito(string mensaje)
    {
        HayError = false;
        MensajeExito = mensaje;
        HayExito = true;
    }
}