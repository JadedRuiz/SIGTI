using AuthComponent.Admin.Core.Interfaces;
using AuthComponent.Shared.DTOs;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using System;
using System.Threading.Tasks;

namespace AuthComponent.Admin.Controls
{
    public sealed partial class AddTecnologiaControl : UserControl
    {
        private readonly ICatalogoService _catalogoService;

        public AddTecnologiaControl(string nombrePrellenado = "")
        {
            InitializeComponent();

            var app = (App)Application.Current;
            _catalogoService = app.Services.GetRequiredService<ICatalogoService>();

            TxtNombre.Text = nombrePrellenado;
        }

        // Este es el método clave que retorna el objeto listo
        public async Task<LenguajeDto> GetNuevoLenguaje()
        {
            var c = ColorPickerControl.Color;
            string hexColor = $"#{c.R:X2}{c.G:X2}{c.B:X2}";

            var request = new NuevoLenguajeRequest
            {
                Nombre = TxtNombre.Text,
                Version = TxtVersion.Text,
                HexColor = hexColor,
                Descripcion = CmbTipo.Text
            };

            try
            {
                return await _catalogoService.NuevoLenguaje(request);
            }
            catch
            {

                throw;
            }
        }
    }
}