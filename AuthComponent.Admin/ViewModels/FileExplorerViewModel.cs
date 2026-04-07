using AuthComponent.Admin.Core.Interfaces;
using AuthComponent.Shared.DTOs;
using CommunityToolkit.Mvvm.ComponentModel;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;

namespace AuthComponent.Admin.ViewModels
{
    public partial class FileExplorerViewModel : ObservableObject
    {
        private readonly IFileExplorerService _service;
        private readonly FileExplorerDto _config;

        private readonly Stack<CarpetaDto> _historialAtras = new();
        private readonly Stack<CarpetaDto> _historialAdelante = new();
        private CarpetaDto? _carpetaActual;

        [ObservableProperty] private ObservableCollection<ElementoExplorerDto> _elementos = new();
        [ObservableProperty] private ObservableCollection<CarpetaDto> _carpetasArbol = new();
        [ObservableProperty] private ElementoExplorerDto? _elementoSeleccionado;
        [ObservableProperty] private bool _isLoading;
        [ObservableProperty] private bool _puedeAtras;
        [ObservableProperty] private bool _puedeAdelante;
        [ObservableProperty] private string? _errorMessage;

        public Action<ElementoExplorerDto>? OnArchivoSeleccionado { get; set; }
        public event Action? ContenidoCargado;
        public event Action<string>? ErrorOcurrido;

        public FileExplorerViewModel(FileExplorerDto config, IFileExplorerService service)
        {
            _config = config;
            _service = service;
        }

        public async Task InicializarAsync()
        {
            IsLoading = true;
            var response = await _service.GetCarpetasRaizAsync(0, _config.IsPublic);
            IsLoading = false;

            if (!response.Success) { ErrorOcurrido?.Invoke(response.Message); return; }

            _carpetaActual = response.Data;
            CarpetasArbol.Clear();
            CarpetasArbol.Add(response.Data);
            await CargarContenidoAsync(response.Data);
            ContenidoCargado?.Invoke();
        }

        public async Task AbrirCarpetaAsync(CarpetaDto carpeta)
        {
            if (_carpetaActual != null)
            {
                _historialAtras.Push(_carpetaActual);
                _historialAdelante.Clear();
            }

            IsLoading = true;
            var response = await _service.GetContenidoCarpetaAsync(carpeta.Id);
            IsLoading = false;

            if (!response.Success) { ErrorOcurrido?.Invoke(response.Message); return; }

            _carpetaActual = response.Data;
            await CargarContenidoAsync(response.Data);
            ActualizarNavegacion();
            ContenidoCargado?.Invoke();
        }

        public async Task AtrasAsync()
        {
            if (!_historialAtras.Any()) return;

            if (_carpetaActual != null)
                _historialAdelante.Push(_carpetaActual);

            var anterior = _historialAtras.Pop();

            IsLoading = true;
            var response = await _service.GetContenidoCarpetaAsync(anterior.Id);
            IsLoading = false;

            if (!response.Success) { ErrorOcurrido?.Invoke(response.Message); return; }

            _carpetaActual = response.Data;
            await CargarContenidoAsync(response.Data);
            ActualizarNavegacion(); 
            ContenidoCargado?.Invoke();
        }

        public async Task AdelanteAsync()
        {
            if (!_historialAdelante.Any()) return;

            if (_carpetaActual != null)
                _historialAtras.Push(_carpetaActual);

            var siguiente = _historialAdelante.Pop();

            IsLoading = true;
            var response = await _service.GetContenidoCarpetaAsync(siguiente.Id);
            IsLoading = false;

            if (!response.Success) { ErrorOcurrido?.Invoke(response.Message); return; }

            _carpetaActual = response.Data;
            await CargarContenidoAsync(response.Data);
            ActualizarNavegacion();
            ContenidoCargado?.Invoke();
        }

        public async Task ElementoClickAsync(ElementoExplorerDto elemento)
        {
            if (elemento.Tipo == TipoElemento.Carpeta)
                await AbrirCarpetaAsync(new CarpetaDto { Id = elemento.Id, Nombre = elemento.Nombre });
            else
            {
                ElementoSeleccionado = elemento;
                if (_config.Tipo == 1)
                    OnArchivoSeleccionado?.Invoke(elemento);
            }
        }

        private async Task CargarContenidoAsync(CarpetaDto carpeta)
        {
            Elementos.Clear();

            foreach (var sub in carpeta.SubCarpetas)
                Elementos.Add(ElementoExplorerDto.DesdeCarpeta(sub));

            foreach (var arch in carpeta.Archivos)
            {
                if (_config.Accept.Any() && !_config.Accept.Contains(arch.TipoArchivo.ToLower()))
                    continue;
                Elementos.Add(ElementoExplorerDto.DesdeArchivo(arch));
            }
        }

        private void ActualizarNavegacion()
        {
            PuedeAtras = _historialAtras.Any();
            PuedeAdelante = _historialAdelante.Any();
        }
    }
}