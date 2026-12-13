using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Avalonia.Platform.Storage;
using TiendaSegundaMano;

namespace ControlAlmacen.Services;

public class FilePickerService
{
    public async Task<IReadOnlyList<IStorageFile>> SeleccionaImagenes()
    {
        var ventana = App.Current?.ApplicationLifetime as Avalonia.Controls.ApplicationLifetimes
            .IClassicDesktopStyleApplicationLifetime;
        var window = ventana?.MainWindow;
        if (window == null)
        {
            return Array.Empty<IStorageFile>();
        }

        return await window.StorageProvider.OpenFilePickerAsync(
            new FilePickerOpenOptions
            {
                Title = "Seleccionar Imágenes",
                AllowMultiple = true,
                FileTypeFilter =
                [
                    new FilePickerFileType("Imágenes")
                    {
                        Patterns = ["*.jpg", "*.jpeg", "*.png", "*.webp"]
                    }
                ]
            });
    }
}