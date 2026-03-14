using AuthComponent.Admin.Core.Interfaces;
using AuthComponent.Shared.DTOs;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;

namespace AuthComponent.Admin.ViewModels
{
    public partial class PlataformaIntViewModel : ObservableObject
    {
        #region 1. Servicios y Header
        private readonly IPlataformaService _service;

        [ObservableProperty]
        private HeaderViewModel _headerVM;

        public PlataformaIntViewModel(IPlataformaService service)
        {
            _service = service;
            HeaderVM = new HeaderViewModel();
        }
        #endregion

        #region 2. Filtros y Propiedades Observables

        [ObservableProperty]
        [NotifyCanExecuteChangedFor(nameof(ClearFiltersCommand))]
        private string _searchText = string.Empty;

        [ObservableProperty]
        [NotifyCanExecuteChangedFor(nameof(ClearFiltersCommand))]
        private ComboBox<int>? _selectedAmbiente;
        partial void OnSelectedAmbienteChanged(ComboBox<int>? value) => ResetAndSearch();

        [ObservableProperty]
        [NotifyCanExecuteChangedFor(nameof(ClearFiltersCommand))]
        private ComboBox<int>? _selectedLenguaje;
        partial void OnSelectedLenguajeChanged(ComboBox<int>? value) => ResetAndSearch();

        [ObservableProperty]
        [NotifyCanExecuteChangedFor(nameof(ClearFiltersCommand))]
        private ComboBox<int>? _selectedEstatus;
        partial void OnSelectedEstatusChanged(ComboBox<int>? value) => ResetAndSearch();
        #endregion

        #region 3. Colecciones de Datos
        // Datos Principales
        public ObservableCollection<PlataformasDto> Plataformas { get; } = new();

        // Catálogos para los Filtros
        public ObservableCollection<ComboBox<int>> Ambientes { get; } = new();
        public ObservableCollection<ComboBox<int>> Lenguajes { get; } = new();
        public ObservableCollection<ComboBox<int>> Estatus { get; } = new();
        #endregion

        #region 4. Paginación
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

        #region 5. Lógica de Búsqueda (Core)
        [RelayCommand]
        public async Task SearchAsync()
        {
            try
            {
                var request = new PlataformasRequest
                {
                    Page = CurrentPage,
                    Rows = 10,
                    Search = SearchText,
                    AmbienteId = SelectedAmbiente?.Value,
                    LenguajeId = SelectedLenguaje?.Value,
                    EstatusId = SelectedEstatus?.Value,
                };

                var resultado = await _service.GetPlataformasAsync(request);

                if (resultado != null && resultado.Data != null)
                {
                    Plataformas.Clear();

                    if (resultado.Data.Any()) {
                        HasRecords = true;
                        foreach (var item in resultado.Data)
                        {
                            if (item != null)
                            {
                                if (item.Ambientes == null || !item.Ambientes.Any())
                                {
                                    item.Ambientes = new List<AmbienteDto>
                                    {
                                        new AmbienteDto
                                        {
                                            Ambiente = "N/A",
                                            Dominio = "-",
                                            IpServidor = "-",
                                            TipoServidor = string.Empty,
                                            IpBaseDatos = "-",
                                            TipoBaseDatos = string.Empty,
                                            Estatus = "-"
                                        }
                                    };
                                }

                                Plataformas.Add(item);
                            }
                        }
                    } else
                        HasRecords = false;

                    // 2. Actualizamos Paginación
                    TotalRecords = resultado.TotalRecords;
                    TotalPages = request.Rows > 0
                        ? (int)Math.Ceiling((double)TotalRecords / request.Rows)
                        : 1;

                    if (TotalPages == 0) TotalPages = 1;
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error en SearchAsync: {ex.Message}");
            }
        }

        // Método auxiliar para resetear paginación al filtrar
        private void ResetAndSearch()
        {
            CurrentPage = 1;
            SearchCommand.Execute(null);
        }
        #endregion

        #region 6. Comandos de Navegación y UI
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

        private bool CanGoPrevious() => CurrentPage > 1;
        private bool CanGoNext() => CurrentPage < TotalPages;

        [RelayCommand(CanExecute = nameof(CanClearFilters))]
        private void ClearFilters()
        {
            _searchText = string.Empty;
            OnPropertyChanged(nameof(SearchText));

            _selectedAmbiente = null;
            OnPropertyChanged(nameof(SelectedAmbiente));

            _selectedLenguaje = null;
            OnPropertyChanged(nameof(SelectedLenguaje));

            _selectedEstatus = null;
            OnPropertyChanged(nameof(SelectedEstatus));

            // Ejecutamos la búsqueda final limpia
            ResetAndSearch();
        }

        private bool CanClearFilters()
        {
            return !string.IsNullOrEmpty(SearchText) ||
                   SelectedAmbiente != null ||
                   SelectedLenguaje != null ||
                   SelectedEstatus != null;
        }
        #endregion
    }
}