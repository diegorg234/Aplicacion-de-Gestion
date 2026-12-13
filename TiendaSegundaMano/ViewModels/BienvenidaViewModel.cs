using CommunityToolkit.Mvvm.Input;
using Material.Icons;
using TiendaSegundaMano.Services;

namespace TiendaSegundaMano.ViewModels;

public partial class BienvenidaViewModel : ViewModelBase
{
    private readonly NavigationService? _navigationService;

 
    public BienvenidaViewModel()
    {
        Titulo = "Inicio";
        Icono = MaterialIconKind.Home;
    }

    public BienvenidaViewModel(NavigationService navigationService)
    {
        _navigationService = navigationService;
        Titulo = "Inicio";
        Icono = MaterialIconKind.Home;
    }

    [RelayCommand]
    private void IrAPublicar()
    {
        if (_navigationService != null)
            _navigationService.VistaActual = _navigationService.VistaAltas;
    }

    [RelayCommand]
    private void IrAExplorar()
    {
        if (_navigationService != null)
            _navigationService.VistaActual = _navigationService.VistaConsultas;
    }
}
