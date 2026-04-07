using AuthComponent.Admin.Core.Interfaces;
using AuthComponent.Admin.ViewModels;
using AuthComponent.Shared.DTOs;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Input;
using System;
using System.Xml.Linq;

namespace AuthComponent.Admin.Controls
{
    public sealed partial class UIFileExplorer : UserControl
    {
        public FileExplorerViewModel ViewModel { get; private set; }
        public event EventHandler<ElementoExplorerDto>? ArchivoSeleccionado;
        private bool _esVistaIconos = true;

        public UIFileExplorer(FileExplorerDto config, IFileExplorerService service)
        {
            InitializeComponent();
            ViewModel = new FileExplorerViewModel(config, service);

            ViewModel.OnArchivoSeleccionado = (e) => ArchivoSeleccionado?.Invoke(this, e);
            ViewModel.ContenidoCargado += OnContenidoCargado;
            ViewModel.ErrorOcurrido += OnErrorOcurrido;

            BtnAtras.Click += async (_, _) => await ViewModel.AtrasAsync();
            BtnAdelante.Click += async (_, _) => await ViewModel.AdelanteAsync();
            BtnToggleVista.Click += (_, _) =>
            {
                _esVistaIconos = !_esVistaIconos;
                ActualizarVista();

                var icon = (FontIcon)BtnToggleVista.Content;
                icon.Glyph = _esVistaIconos ? "\uF0E2" : "\uE8FD";
            };

            ViewModel.PropertyChanged += (_, e) =>
            {
                if (e.PropertyName == nameof(ViewModel.PuedeAtras) ||
                    e.PropertyName == nameof(ViewModel.PuedeAdelante))
                    ActualizarBotones();
            };

            this.Loaded += UIFileExplorer_Loaded;
        }

        private async void UIFileExplorer_Loaded(object sender, RoutedEventArgs e)
        {
            await ViewModel.InicializarAsync();
            ArbolCarpetas.ItemsSource = ViewModel.CarpetasArbol;
            GridIconos.ItemsSource = ViewModel.Elementos;
            ListaArchivos.ItemsSource = ViewModel.Elementos;
        }

        private void OnContenidoCargado()
        {
            ErrorBar.IsOpen = false;
            ActualizarVista();
            TxtStatus.Text = $"{ViewModel.Elementos.Count} elemento(s)";
            EstadoVacio.Visibility = ViewModel.Elementos.Count == 0
                ? Visibility.Visible : Visibility.Collapsed;
            ActualizarBotones();
        }

        private void OnErrorOcurrido(string mensaje)
        {
            VistaIconosScroll.Visibility = Visibility.Collapsed;
            EstadoVacio.Visibility = Visibility.Collapsed;
            ErrorBar.Message = mensaje;
            ErrorBar.IsOpen = true;
        }

        private void ActualizarVista()
        {
            VistaIconosScroll.Visibility = _esVistaIconos ? Visibility.Visible : Visibility.Collapsed;
            ListaArchivos.Visibility = _esVistaIconos ? Visibility.Collapsed : Visibility.Visible;
        }

        private void ActualizarBotones()
        {
            BtnAtras.IsEnabled = ViewModel.PuedeAtras;
            BtnAdelante.IsEnabled = ViewModel.PuedeAdelante;
        }

        private async void ArbolCarpetas_ItemInvoked(TreeView sender, TreeViewItemInvokedEventArgs args)
        {
            if (args.InvokedItem is CarpetaDto carpeta)
                await ViewModel.AbrirCarpetaAsync(carpeta);
        }

        private async void Elemento_DoubleTapped(object sender, DoubleTappedRoutedEventArgs e)
        {
            if (e.OriginalSource is FrameworkElement { DataContext: ElementoExplorerDto elemento })
                await ViewModel.ElementoClickAsync(elemento);
        }

        private ElementoExplorerDto? ObtenerElementoDesdeContextMenu(object sender)
        {
            if (sender is FrameworkElement { DataContext: ElementoExplorerDto elemento })
                return elemento;
            return null;
        }

        private async void CtxItem_Abrir_Click(object sender, RoutedEventArgs e)
        {
            var elemento = ObtenerElementoDesdeContextMenu(sender);
            if (elemento != null) await ViewModel.ElementoClickAsync(elemento);
        }

        private void CtxItem_GenerarUrl_Click(object sender, RoutedEventArgs e)
        {
            var elemento = ObtenerElementoDesdeContextMenu(sender);
            if (elemento?.Tipo == TipoElemento.Archivo)
                _ = DialogGenerarUrl.ShowAsync();
        }

        private async void CtxItem_Eliminar_Click(object sender, RoutedEventArgs e)
        {
            var elemento = ObtenerElementoDesdeContextMenu(sender);
            if (elemento == null) return;

            var dialog = new ContentDialog
            {
                Title = "Confirmar eliminación",
                Content = $"¿Eliminar '{elemento.Nombre}'?",
                PrimaryButtonText = "Eliminar",
                CloseButtonText = "Cancelar",
                XamlRoot = XamlRoot
            };

            if (await dialog.ShowAsync() == ContentDialogResult.Primary)
                return;
        }

        private async void CtxContenedor_NuevaCarpeta_Click(object sender, RoutedEventArgs e)
        {
            await DialogNuevaCarpeta.ShowAsync();
        }

        private void GridIconos_ItemClick(object sender, ItemClickEventArgs e)
        {
            if (e.ClickedItem is ElementoExplorerDto elemento)
            {
                TxtStatus.Text = elemento.Tipo == TipoElemento.Archivo
                    ? $"1 elemento seleccionado · {elemento.SizeFormateado}"
                    : "1 elemento seleccionado";
            }
        }
    }
}