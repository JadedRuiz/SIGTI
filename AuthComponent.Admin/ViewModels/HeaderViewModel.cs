using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace AuthComponent.Admin.ViewModels
{
    public partial class HeaderViewModel : ObservableObject
    {
        [ObservableProperty]
        private string? _titulo;

        [ObservableProperty]
        private string? _descripcion;

        [ObservableProperty]
        private string? _tag;

        [ObservableProperty]
        private string? _documentacion;

        [ObservableProperty]
        private bool _bFavorito = false;

        [ObservableProperty]
        private bool _bReporte = false;

        [RelayCommand]
        private void ToggleFav() // Corregí el typo "Toogle" -> "Toggle"
        {
            BFavorito = !BFavorito;
            // Aquí se llama al servicio real si fuera necesario
            // _favoritosService.UpdateState(BFavorito);
        }
    }
}