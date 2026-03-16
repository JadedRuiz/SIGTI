using AuthComponent.Admin.Core.Extensions;
using AuthComponent.Admin.Core.Interfaces;
using AuthComponent.Shared.DTOs;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Microsoft.UI.Xaml;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;

namespace AuthComponent.Admin.ViewModels.Catalogos
{
    public partial class CatalogoViewModel : ObservableObject
    {
        #region [Servicios, Header & Parametros]
        private bool _bBusqueda = false;

        private readonly ICatalogoService _catalogoService;

        [ObservableProperty]
        private HeaderViewModel _headerVM;

        [ObservableProperty]
        private string _tag; 
        
        #endregion

        public CatalogoViewModel(ICatalogoService catalogoService)
        {
            this._catalogoService = catalogoService;
            HeaderVM = new HeaderViewModel();
        }

        #region [Colleciones]
        public ObservableCollection<ComboBox<string>> ComboTipos { get; } = new();
        #endregion

        #region [Propiedades]
        [ObservableProperty]
        private ObservableCollection<CatalogosDto> _catalogo = new();

        [ObservableProperty]
        private ObservableCollection<string> _columnasVisibles = new(); 

        [ObservableProperty]
        private string _searchText = string.Empty;

        [ObservableProperty]
        private ComboBox<string>? _selectedComboTipo;
        #endregion

        #region [Paginación]
        [ObservableProperty]
        [NotifyCanExecuteChangedFor(nameof(PreviousPageCommand))]
        [NotifyCanExecuteChangedFor(nameof(NextPageCommand))]
        private int _currentPage = 1;

        [ObservableProperty]
        [NotifyCanExecuteChangedFor(nameof(NextPageCommand))]
        private int _totalPages = 1;

        [ObservableProperty]
        private int _totalRecords;

        [ObservableProperty]
        private bool _hasRecords = true;
        #endregion

        #region [Eventos]
        partial void OnTagChanged(string value)
        {
            if (!string.IsNullOrEmpty(value))
                SearchCommand.Execute(null);
        }

        partial void OnSelectedComboTipoChanged(ComboBox<string>? value)
        {
            if (value != null)
            {
                CurrentPage = 1;
                SearchCommand.Execute(null);
            }
        }

        partial void OnSearchTextChanged(string value)
        {
            if (string.IsNullOrEmpty(value))
            {
                if (_bBusqueda)
                {
                    CurrentPage = 1;
                    _bBusqueda = false;
                    SearchCommand.Execute(null);
                }
            }
        }
        #endregion

        #region [WinUI]
        public Visibility IsTipoVisible => (Tag?.ToString()?.Replace("Page", "") is "Tecnologias" or "Estatus")
            ? Visibility.Visible
            : Visibility.Collapsed;
        #endregion

        #region [Core]
        [RelayCommand]
        public async Task SearchAsync()
        {
            try
            {
                var request = new CatalogosRequestDto
                {
                    Catalogo = Tag.Replace("Page", ""),
                    Page = CurrentPage,
                    Rows = 10,
                    Filtros = new FiltersRequest
                    {
                        Tipo = SelectedComboTipo?.Value ?? ""
                    },
                    Search = SearchText,
                };
                var response = await _catalogoService.GetCatalogoAsync(request);

                if (response != null && response.Total > 0)
                {
                    HasRecords = true;
                    ColumnasVisibles.ReplaceWith(response.Columnas);
                    Catalogo.ReplaceWith(response.Data);
                }
                else
                    HasRecords = false;

                TotalRecords = response.Total;
                TotalPages = request.Rows > 0
                    ? (int)Math.Ceiling((double)TotalRecords / request.Rows)
                    : 1;

                if (TotalPages == 0) TotalPages = 1;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error en SearchAsync: {ex.Message}");
            }
        }

        [RelayCommand(CanExecute = nameof(CanGoPrevious))]
        private async Task PreviousPage()
        {
            if (CurrentPage > 1)
            {
                CurrentPage--;
                await SearchAsync();
            }
        }

        [RelayCommand(CanExecute = nameof(CanGoNext))]
        private async Task NextPage()
        {
            if (CurrentPage < TotalPages)
            {
                CurrentPage++;
                await SearchAsync();
            }
        }

        [RelayCommand]
        private void BusquedaActive()
        {
            _bBusqueda = true;
        }
        #endregion

        #region [Métodos privado]
        private bool CanGoPrevious() => CurrentPage > 1;
        private bool CanGoNext() => CurrentPage < TotalPages;
        private void ResetAndSearch()
        {
            CurrentPage = 1;
            SearchCommand.Execute(null);
        }
        private bool CanClearFilters()
        {
            return !string.IsNullOrEmpty(SearchText);
        }
        #endregion
    }
}
