using AuthComponent.Admin.Core.Guard;
using AuthComponent.Admin.Core.Interfaces;
using AuthComponent.Admin.ViewModels;
using AuthComponent.Shared.DTOs;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Navigation;
using AuthComponent.Admin.Pages.Forms;
using System;
using System.Linq;
using System.Collections.Generic;

namespace AuthComponent.Admin.Pages.Plataformas
{
    public sealed partial class PlataformasIntPage : Page
    {
        #region 1. Dependencies & Constructor
        public PlataformaIntViewModel ViewModel { get; set; }
        private readonly IPlataformaService _plataformaService;
        private readonly ICatalogoService _catalogoService;

        public PlataformasIntPage()
        {
            InitializeComponent();

            var app = (App)Application.Current;
            _plataformaService = app.Services.GetRequiredService<IPlataformaService>();
            _catalogoService = app.Services.GetRequiredService<ICatalogoService>();

            ViewModel = new PlataformaIntViewModel(_plataformaService);

            // Suscripción a eventos del ciclo de vida
            this.Loaded += PlataformasIntPage_Loaded;
        }
        #endregion

        #region 2. Lifecycle & Navigation
        private async void PlataformasIntPage_Loaded(object sender, RoutedEventArgs e)
        {
            //try
            //{
            //    // Carga inicial de catálogos
            //    var ambientes = await _catalogoService.GetCatalogoComboAsync("Ambientes");
            //    if (ambientes.Success)
            //    {
            //        foreach (var item in ambientes.Data as List<ComboBox<int>>)
            //        {
            //            ViewModel.Ambientes.Add(item);
            //        }
            //    }

            //    // Carga Inicial de Lenguajes
            //    var lenguajes = await _catalogoService.GetCatalogoComboAsync("Tecnologias", "L");
            //    if (lenguajes != null)
            //    {
            //        foreach (var item in lenguajes.Data as List<ComboBox<int>>)
            //        {
            //            ViewModel.Lenguajes.Add(item);
            //        }
            //    }

            //    // Carga Inicial de Estatus
            //    var estatus = await _catalogoService.GetCatalogoComboAsync("Estatus", "P");
            //    if (estatus != null)
            //    {
            //        foreach (var item in estatus.Data as List<ComboBox<int>>)
            //        {
            //            ViewModel.Estatus.Add(item);
            //        }
            //    }
            //}
            //catch (Exception ex)
            //{
            //    System.Diagnostics.Debug.WriteLine($"Error cargando catálogos: {ex.Message}");
            //}
        }

        protected override async void OnNavigatedTo(NavigationEventArgs e)
        {
            base.OnNavigatedTo(e);
            LoadHeaderData();

            // Ejecutar búsqueda inicial si es posible
            if (ViewModel.SearchCommand.CanExecute(null))
            {
                await ViewModel.SearchCommand.ExecuteAsync(null);
            }
        }

        private void LoadHeaderData()
        {
            if (SessionManager.CurrentUser?.Menu == null) return;

            var parentData = SessionManager.CurrentUser.Menu.FirstOrDefault(m => m.Tag == "PlataformasPage");
            if (parentData != null && parentData.SubMenu != null)
            {
                var pageData = parentData.SubMenu.FirstOrDefault(s => s.Tag == "PlataformasIntPage");
                if (pageData != null)
                {
                    ViewModel.HeaderVM.Titulo = pageData.Title;
                    ViewModel.HeaderVM.Descripcion = pageData.Description;
                    ViewModel.HeaderVM.Tag = pageData.Tag;
                    ViewModel.HeaderVM.Documentacion = "https://learn.microsoft.com/es-es/windows/apps/design/signature-experiences/iconography#system-icons";
                    ViewModel.HeaderVM.BReporte = true;
                }
            }
        }
        #endregion

        //#region 3. UI Logic Helpers (Static methods for x:Bind)
        ///// <summary>
        ///// Helper's para manipular Visualizacion de la tabla
        ///// </summary>
        //public static Visibility InvertBoolToVis(bool hasRecords)
        //{
        //    return hasRecords ? Visibility.Collapsed : Visibility.Visible;
        //}

        //public static Visibility BoolToVis(bool hasRecords)
        //{
        //    return hasRecords ? Visibility.Visible : Visibility.Collapsed;
        //}

        ///// <summary>
        ///// Determina si el Dropdown de ambientes debe estar habilitado.
        ///// Retorna true si hay más de 1 ambiente.
        ///// </summary>
        //public static bool IsMultiAmbiente(PlataformasDto p)
        //{
        //    return p != null && p.Ambientes != null && p.Ambientes.Count > 1;
        //}

        ///// <summary>
        ///// Métodos que se ejecutan cada que se actualiza el ComboBox
        ///// </summary>
        //private void CmbAmbientes_Loaded(object sender, RoutedEventArgs e)
        //{
        //    if (sender is Microsoft.UI.Xaml.Controls.ComboBox cmb)
        //    {
        //        cmb.DataContextChanged -= CmbAmbientes_DataContextChanged;
        //        cmb.DataContextChanged += CmbAmbientes_DataContextChanged;

        //        ValidateSelection(cmb);
        //    }
        //}

        //private void CmbAmbientes_DataContextChanged(FrameworkElement sender, DataContextChangedEventArgs args)
        //{
        //    if (sender is Microsoft.UI.Xaml.Controls.ComboBox cmb)
        //    {
        //        ValidateSelection(cmb);
        //    }
        //}

        //private void ValidateSelection(Microsoft.UI.Xaml.Controls.ComboBox cmb)
        //{
        //    if (cmb.Items.Count > 0 && cmb.SelectedIndex == -1)
        //    {
        //        cmb.SelectedIndex = 0;
        //    }
        //}
        //#endregion

        //#region 4. Event Handlers
        //private void MainTabView_TabCloseRequested(TabView sender, TabViewTabCloseRequestedEventArgs args)
        //{
        //    sender.TabItems.Remove(args.Tab);
        //}

        //private void MainTabView_AddTabButtonClick(TabView sender, object args)
        //{
        //    // 1. Preparar el contenido (Frame + Page)
        //    Frame formFrame = new Frame();
        //    formFrame.Navigate(typeof(CatalogoForm), "Tecnologias");

        //    // 2. LLAMAR AL LAYOUT GLOBAL
        //    Layout.Current.OpenDrawer(
        //        "Nueva Plataforma",
        //        "Ingresa los datos del sistema",
        //        formFrame
        //    );
        //}

        //private void ListView_ItemClick(object sender, ItemClickEventArgs e)
        //{
        //    if (e.ClickedItem is PlataformasDto plataforma)
        //    {
        //        OpenPlatformDetails(plataforma);
        //    }
        //}

        //private void OpenPlatformDetails(PlataformasDto plataforma)
        //{
        //    var existTab = MainTabView.TabItems
        //                    .OfType<TabViewItem>()
        //                    .FirstOrDefault(t => t.Tag != null && t.Tag.ToString() == plataforma.Id.ToString());

        //    if (existTab != null)
        //    {
        //        MainTabView.SelectedItem = existTab;
        //        return;
        //    }

        //    var newTab = new TabViewItem
        //    {
        //        Header = plataforma.Siglas.ToString(),
        //        Tag = plataforma.Id.ToString(),
        //        IconSource = new SymbolIconSource { Symbol = Symbol.Globe }
        //    };

        //    Frame contentFrame = new Frame();
        //    contentFrame.Content = new TextBlock
        //    {
        //        Text = $"Detalles de {plataforma.Nombre}",
        //        FontSize = 24
        //    };

        //    newTab.Content = contentFrame;
        //    MainTabView.TabItems.Add(newTab);
        //    MainTabView.SelectedItem = newTab;
        //}
        //#endregion
    }
}