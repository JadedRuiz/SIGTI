using AuthComponent.Admin.Core.Interfaces;
using AuthComponent.Shared.DTOs;
using AuthComponent.Shared.Models;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System.Collections.ObjectModel;
using System.Threading.Tasks;
using System.Collections.Generic;
using System.Linq;
using System;

namespace AuthComponent.Admin.ViewModels
{
    public partial class NuevaPlataformaViewModel : ObservableObject
    {
        private readonly ICatalogoService _catalogoService;
        private readonly Dictionary<int, AmbienteFormData> _ambientesCache = new();

        public NuevaPlataformaViewModel(ICatalogoService catalogoService)
        {
            _catalogoService = catalogoService;

            // Inicializar datos estáticos o sincrónicos aquí si es necesario
            CargarAmbientesLocales();
        }

        #region Propiedades: Datos Generales

        [ObservableProperty] private string _nombre = string.Empty;
        [ObservableProperty] private string _siglas = string.Empty;
        [ObservableProperty] private string _descripcion = string.Empty;
        [ObservableProperty] private string _responsableNombre = string.Empty;
        [ObservableProperty] private string _responsableCorreo = string.Empty;

        #endregion

        #region Propiedades: Ambientes

        [ObservableProperty] private string _currentDominio = string.Empty;
        [ObservableProperty] private string _currentIpServidor = string.Empty;
        [ObservableProperty] private string _currentTipoServidor = string.Empty;
        [ObservableProperty] private string _currentIpBD = string.Empty;
        [ObservableProperty] private string _currentTipoBD = string.Empty;
        [ObservableProperty] private string _currentEstatus = string.Empty;

        public ObservableCollection<ComboBox> CatalogoAmbientes { get; } = new();

        [ObservableProperty]
        private ComboBox? _selectedAmbiente;

        partial void OnSelectedAmbienteChanged(ComboBox? oldValue, ComboBox? newValue)
        {
            if (oldValue != null) SaveEnvironmentData(oldValue.Value);
            if (newValue != null) LoadEnvironmentData(newValue.Value);
        }

        #endregion

        #region Propiedades: Lenguajes

        public ObservableCollection<LenguajeDto> CatalogoLenguajes { get; } = new();
        public ObservableCollection<LenguajeDto> LenguajesSeleccionados { get; } = new();
        public ObservableCollection<LenguajeDto> LenguajesSugeridos { get; } = new();

        [ObservableProperty]
        private string _lenguajeSearchText = string.Empty;

        #endregion

        #region Comandos de Carga e Inicialización

        [RelayCommand]
        public async Task LoadDataAsync()
        {
            try
            {
                var lenguajes = await _catalogoService.GetCatLenguajesAsync();

                if (lenguajes != null)
                {
                    CatalogoLenguajes.Clear();
                    foreach (var item in lenguajes)
                    {
                        CatalogoLenguajes.Add(item);
                    }
                }
            }
            catch
            {
                System.Diagnostics.Debug.WriteLine($"Error cargando catálogos");
            }
        }

        private void CargarAmbientesLocales()
        {
            CatalogoAmbientes.Add(new ComboBox { Value = 1, Key = "DESARROLLO" });
            CatalogoAmbientes.Add(new ComboBox { Value = 2, Key = "QA" });
            CatalogoAmbientes.Add(new ComboBox { Value = 3, Key = "PRODUCCION" });
        }

        #endregion

        #region Lógica de Negocio: Ambientes

        private void SaveEnvironmentData(int ambienteId)
        {
            if (!_ambientesCache.ContainsKey(ambienteId))
                _ambientesCache[ambienteId] = new AmbienteFormData();

            var data = _ambientesCache[ambienteId];
            data.Dominio = CurrentDominio;
            data.IpServidor = CurrentIpServidor;
            data.IpBD = CurrentIpBD;
            data.Estatus = CurrentEstatus;
        }

        private void LoadEnvironmentData(int ambienteId)
        {
            if (_ambientesCache.TryGetValue(ambienteId, out var data))
            {
                CurrentDominio = data.Dominio;
                CurrentIpServidor = data.IpServidor;
                CurrentIpBD = data.IpBD;
                CurrentEstatus = data.Estatus;
            }
            else
            {
                CurrentDominio = string.Empty;
                CurrentIpServidor = string.Empty;
                CurrentIpBD = string.Empty;
                CurrentEstatus = string.Empty;
            }
        }

        #endregion

        #region Lógica de Negocio: Lenguajes

        [RelayCommand]
        private void FilterLenguajes(string query)
        {
            LenguajesSugeridos.Clear();

            if (string.IsNullOrWhiteSpace(query)) return;

            var matches = CatalogoLenguajes
                .Where(l => l.Nombre.Contains(query, StringComparison.OrdinalIgnoreCase) &&
                           !LenguajesSeleccionados.Any(s => s.Id == l.Id));

            foreach (var item in matches)
            {
                LenguajesSugeridos.Add(item);
            }
        }

        [RelayCommand]
        private void AddLenguaje(LenguajeDto lenguaje)
        {
            if (lenguaje != null && !LenguajesSeleccionados.Contains(lenguaje))
            {
                LenguajesSeleccionados.Add(lenguaje);
            }
        }

        [RelayCommand]
        private void RemoveLenguaje(LenguajeDto lenguaje)
        {
            if (LenguajesSeleccionados.Contains(lenguaje))
            {
                LenguajesSeleccionados.Remove(lenguaje);
            }
        }

        #endregion
    }

    public class AmbienteFormData
    {
        public string Dominio { get; set; } = string.Empty;
        public string IpServidor { get; set; } = string.Empty;
        public string IpBD { get; set; } = string.Empty;
        public string Estatus { get; set; } = string.Empty;
    }
}