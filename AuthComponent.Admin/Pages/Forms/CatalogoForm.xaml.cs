using AuthComponent.Admin.Core.Interfaces;
using AuthComponent.Shared.Constants;
using AuthComponent.Shared.DTOs;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.UI;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Media.Imaging;
using Microsoft.UI.Xaml.Navigation;
using System;
using System.Collections.Generic;
using System.Linq;

namespace AuthComponent.Admin.Pages.Forms;

public sealed partial class CatalogoForm : Page
{
    private CatalogoFormParams _params = new();
    private List<ComboBox<string>> listaTipos;
    public string SelectedTipo { get; set; }
    private readonly ICatalogoService _catalogoService;

    public CatalogoForm()
    {
        InitializeComponent();
        var app = (App)Application.Current;
        _catalogoService = app.Services.GetRequiredService<ICatalogoService>();
    }

    public CatalogoForm(CatalogoFormParams @params) : this()
    {
        _params = @params;
        InicializarFormulario();
    }

    protected override void OnNavigatedTo(NavigationEventArgs e)
    {
        base.OnNavigatedTo(e);

        if (e.Parameter is CatalogoFormParams @params)
        {
            _params = @params;
            InicializarFormulario();
        }
    }

    private void InicializarFormulario()
    {
        if (_params != null)
        {
            if (_params.Item != null)
                LoadData(_params.Item);

            ConfigureFields(_params.Catalogo);
        }
    }

    private void LoadData(CatalogosDto item)
    {
        if(item.Image != null && !string.IsNullOrEmpty(item.Image.Url))
        {
            PreviewImage.Source = new BitmapImage(new Uri(item.Image.Url));
            PathImage.Text = item.Image.Nombre;
        }

        ClaveInput.Text = item.Clave;
        SiglasInput.Text = item.Siglas;
        NombreInput.Text = item.Nombre;
        DescripcionInput.Text = item.Descripcion;
        VersionInput.Text = item.Version;
        ActivoInput.IsOn = item.Activo;
        SelectedTipo = item.Tipo;

        if (!string.IsNullOrEmpty(item.HexColor))
        {
            try
            {
                string hex = item.HexColor.Replace("#", "");
                var r = Convert.ToByte(hex.Substring(0, 2), 16);
                var g = Convert.ToByte(hex.Substring(2, 2), 16);
                var b = Convert.ToByte(hex.Substring(4, 2), 16);
                var color = ColorHelper.FromArgb(255, r, g, b);

                ColorPickerControl.Color = color;
                PreviewBrush.Color = color;
                PreviewBrushPressed.Color = color;
                PreviewBrushPointer.Color = color;
                TxtHex.Text = item.HexColor;
            }
            catch { /* Hex inválido silenciado */ }
        }
    }

    private void ConfigureFields(string catalogo)
    {
        ImageContent.Visibility = Visibility.Collapsed;
        ClaveInput.Visibility = Visibility.Collapsed;
        SiglasInput.Visibility = Visibility.Collapsed;
        ComboTipo.Visibility = Visibility.Collapsed;
        DescripcionInput.Visibility = Visibility.Collapsed;
        HexColorContent.Visibility = Visibility.Collapsed;
        VersionInput.Visibility = Visibility.Collapsed;
            
        switch(catalogo)
        {
            case "Ambientes":
                SiglasInput.Visibility = Visibility.Visible;
                HexColorContent.Visibility = Visibility.Visible;
                break;
            case "Dependencias":
                SiglasInput.Visibility = Visibility.Visible;
                break;
            case "Estatus":
                ComboTipo.Visibility = Visibility.Visible;
                HexColorContent.Visibility = Visibility.Visible;
                // Llenamos combo
                listaTipos = DiccionarioTipos.TipoEstatus.Map
                .Select(x => new ComboBox<string>
                {
                    Value = x.Key,
                    Key = x.Value
                }).ToList();
                break;
            case "DobleFactor":
                ClaveInput.Visibility = Visibility.Visible;
                DescripcionInput.Visibility = Visibility.Visible;
                break;
            case "Tecnologias":
                ImageContent.Visibility = Visibility.Visible;
                ComboTipo.Visibility = Visibility.Visible;
                HexColorContent.Visibility = Visibility.Visible;
                VersionInput.Visibility = Visibility.Visible;
                // Lllenamos combo
                listaTipos = DiccionarioTipos.TipoTecnologias.Map
                .Select(x => new ComboBox<string>
                {
                    Value = x.Key,
                    Key = x.Value
                }).ToList();
                break;
            default: break;
        }
    }

    private void ColorPickerControl_ColorChanged(ColorPicker sender, ColorChangedEventArgs args)
    {
        // Actualizamos el círculo y el texto HEX al mover el picker
        var color = args.NewColor;
        PreviewBrush.Color = color;
        PreviewBrushPointer.Color = color; 
        PreviewBrushPressed.Color = color;
        TxtHex.Text = $"#{color.R:X2}{color.G:X2}{color.B:X2}";
    }

    private void TxtHex_TextChanging(TextBox sender, TextBoxTextChangingEventArgs args)
    {
        // Permitir actualizar el picker escribiendo el código HEX manualmente
        try
        {
            string hex = sender.Text.Replace("#", "");
            if (hex.Length == 6)
            {
                var r = Convert.ToByte(hex.Substring(0, 2), 16);
                var g = Convert.ToByte(hex.Substring(2, 2), 16);
                var b = Convert.ToByte(hex.Substring(4, 2), 16);
                var color = ColorHelper.FromArgb(255, r, g, b);
                ColorPickerControl.Color = color;
                PreviewBrushPointer.Color = color;
                PreviewBrushPressed.Color = color;
                PreviewBrush.Color = color;
            }
        }
        catch { /* Hex inválido silenciado */ }
    }

    private async void OpenLocalImage_Click(object sender, RoutedEventArgs e)
    {
        var picker = new Windows.Storage.Pickers.FileOpenPicker();

        var hwnd = WinRT.Interop.WindowNative.GetWindowHandle(App.MainWindowInstance);
        WinRT.Interop.InitializeWithWindow.Initialize(picker, hwnd);

        picker.FileTypeFilter.Add(".png");
        picker.FileTypeFilter.Add(".jpg");

        var file = await picker.PickSingleFileAsync();

        if (file != null)
        {
            PathImage.Text = file.Path;
            PreviewImage.Source = new BitmapImage(new Uri(file.Path));
        }
    }

    private void OpenServerExplorer_Click(object sender, RoutedEventArgs e)
    {
        // aquí abrirás tu componente modal
        // cuando devuelva el ID de archivo
        // actualizarás:

        // PathImage.Text = ruta
        // PreviewImage.Source = imagen
    }

    private async void Guardar_Click(object sender, RoutedEventArgs e)
    {
        var resultado = new CatalogoRequestDto
        {
            Catalogo = _params.Catalogo,
            Data = new CatalogosDto
            {
                Id = _params.Item?.Id ?? 0,
                Nombre = NombreInput.Text,
                Siglas = SiglasInput.Text,
                Clave = ClaveInput.Text,
                Descripcion = DescripcionInput.Text,
                Version = VersionInput.Text,
                HexColor = TxtHex.Text,
                Tipo = SelectedTipo,
                Activo = ActivoInput.IsOn,
            }
        };

        BtnSave.IsEnabled = false;
        BtnText.Visibility = Visibility.Collapsed;
        LoadingRing.IsActive = true;
        LoadingRing.Visibility = Visibility.Visible;
        Alert.IsOpen = false;

        var response = await _catalogoService.SaveCatalogoAsync(resultado);

        if (response.Success)
        {
            _params.OnGuardado?.Invoke(resultado.Data);
            return;
        }

        BtnSave.IsEnabled = true;
        BtnText.Visibility = Visibility.Visible;
        LoadingRing.IsActive = false;
        LoadingRing.Visibility = Visibility.Collapsed;
        Alert.Message = response.Message;
        Alert.IsOpen = true;
    }
}
