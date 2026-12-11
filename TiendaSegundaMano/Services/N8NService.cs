using System.Net.Http;
using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Threading.Tasks;
using Avalonia.Collections;
using TiendaSegundaMano.Models;

namespace TiendaSegundaMano.Services;

public class N8NService
{
    private string url = "http://192.168.29.12:11085/webhook";

    private JsonSerializerOptions opciones = new()
    {
        PropertyNameCaseInsensitive = true,
        NumberHandling = JsonNumberHandling.AllowReadingFromString
    };

    public async Task<AvaloniaList<Categoria>> ObtenerCategorias()
    {
        using HttpClient cliente = new();
        return await cliente.GetFromJsonAsync<AvaloniaList<Categoria>>(url + "/categorias", opciones) ?? new();
    }

    public async Task<Categoria?> CrearCategoria(Categoria categoria)
    {
        using HttpClient cliente = new();
        var respuesta = await cliente.PostAsJsonAsync(url + "/categorias", categoria, opciones);
        respuesta.EnsureSuccessStatusCode();
        return await respuesta.Content.ReadFromJsonAsync<Categoria>(opciones);
    }

    public async Task<AvaloniaList<EstadoProducto>> ObtenerEstados()
    {
        using HttpClient cliente = new();
        return await cliente.GetFromJsonAsync<AvaloniaList<EstadoProducto>>(url + "/estados", opciones) ?? new();
    }

    public async Task<EstadoProducto?> CrearEstado(EstadoProducto estado)
    {
        using HttpClient cliente = new();
        var respuesta = await cliente.PostAsJsonAsync(url + "/estados", estado, opciones);
        respuesta.EnsureSuccessStatusCode();
        return await respuesta.Content.ReadFromJsonAsync<EstadoProducto>(opciones);
    }

    public async Task<AvaloniaList<Producto>> ObtenerProductos()
    {
        using HttpClient cliente = new();
        return await cliente.GetFromJsonAsync<AvaloniaList<Producto>>(url + "/productos", opciones) ?? new();
    }

    public async Task<Producto?> CrearProducto(Producto producto)
    {
        using HttpClient cliente = new();
        var respuesta = await cliente.PostAsJsonAsync(url + "/productos", producto, opciones);
        respuesta.EnsureSuccessStatusCode();
        return await respuesta.Content.ReadFromJsonAsync<Producto>(opciones);
    }

    public async Task ModificarProducto(Producto producto)
    {
        using HttpClient cliente = new();
        var respuesta = await cliente.PutAsJsonAsync(url + "/productos", producto, opciones);
        respuesta.EnsureSuccessStatusCode();
    }

    public async Task EliminarProducto(int id)
    {
        using HttpClient cliente = new();
        var respuesta = await cliente.DeleteAsync(url + "/productos?id=" + id);
        respuesta.EnsureSuccessStatusCode();
    }
}