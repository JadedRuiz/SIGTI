using AuthComponent.Admin.Core.Guard;
using AuthComponent.Admin.Core.Interfaces;
using AuthComponent.Admin.Pages.Catalogos;
using AuthComponent.Admin.Pages.Catalogos.Archivos;
using AuthComponent.Admin.Pages.Plataformas;
using AuthComponent.Shared.DTOs;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Media.Animation;
using Microsoft.UI.Xaml.Navigation;
using System;
using System.Collections.Generic;


namespace AuthComponent.Admin.Pages
{
    public sealed partial class Layout : Page
    {
        public static Layout? Current { get; private set; }
        public Layout()
        {
            InitializeComponent();
            Current = this;
            this.Loaded += Layout_Loaded;
        }

        // Método para cambiar de Layout desde otra Page
        public void NavigateFromCard(string tag)
        {
            var itemToSelect = FindInMenu(NavigationMenu.MenuItems, tag);

            if (itemToSelect != null)
            {
                Type pageType = GetPageType(tag);

                if (contentPage.CurrentSourcePageType != pageType)
                {
                    contentPage.Navigate(pageType, tag, new DrillInNavigationTransitionInfo());
                }

                NavigationMenu.SelectedItem = itemToSelect;
            }
        }

        // Método públic para mostrar/collapsar el menú desde MainWindow
        public void ToggleMenu()
        {
            NavigationMenu.IsPaneOpen = !NavigationMenu.IsPaneOpen;
        }

        // Método público para ir atrás
        public void GoBack()
        {
            if (CanGoBack())
            {
                contentPage.GoBack();
            }
        }

        // Método publico para ir atrás desde MainWindow
        public bool CanGoBack()
        {
            return contentPage.CanGoBack;
        }

        // Método para abrir el UiForm
        public void OpenDrawer(string title, string subtitle, object content)
        {
            MainDrawer.Title = title;
            MainDrawer.Subtitle = subtitle;
            MainDrawer.DrawerContent = content;
            GlobalDrawerSplitView.IsPaneOpen = true;
        }

        public void CloseDrawer()
        {
            GlobalDrawerSplitView.IsPaneOpen = false;
            MainDrawer.DrawerContent = null;
        }

        private void MainDrawer_CloseRequested(object sender, RoutedEventArgs e)
        {
            CloseDrawer();
        }

        #region [Métodos privados]
        private async void Layout_Loaded(object sender, RoutedEventArgs e)
        {
            var app = (App)Application.Current;
            var userService = app.Services.GetRequiredService<IUserService>();

            var userProfile = await userService.GetUserProfileAsync();

            if (userProfile != null)
            {
                SessionManager.SetUserData(userProfile);
                CargarMenuDinamico(userProfile.Menu);
            } else
            {
                App.MainWindowInstance.NavigateToLogin();
            }
        }

        private NavigationViewItem FindInMenu(IList<object> items, string tag)
        {
            foreach (NavigationViewItem item in items)
            {
                if (item.Tag?.ToString() == tag) return item;

                // Búsqueda recursiva en hijos
                if (item.MenuItems.Count > 0)
                {
                    var found = FindInMenu(item.MenuItems, tag);
                    if (found != null) return found;
                }
            }
            return null;
        }

        private void CargarMenuDinamico(List<MenuDto> menu)
        {
            // 1. Agregamos el Inicio
            var inicioItem = NavigationMenu.MenuItems[0];
            NavigationMenu.MenuItems.Clear();
            NavigationMenu.MenuItems.Add(inicioItem);

            // 2. Agregamos el menu del usuario
            foreach (var menuItem in menu)
            {
                NavigationMenu.MenuItems.Add(CreateNavItem(menuItem));
            }

            NavigationMenu.SelectedItem = inicioItem;
        }

        private NavigationViewItem CreateNavItem(MenuDto dto)
        {
            var navItem = new NavigationViewItem
            {
                Content = dto.Title,
                Tag = dto.Tag,
                Icon = !string.IsNullOrEmpty(dto.Icon) ? new FontIcon
                {
                    Glyph = dto.Icon,
                    FontFamily = (Microsoft.UI.Xaml.Media.FontFamily)Application.Current.Resources["SymbolThemeFontFamily"]
                } : null
            };

            if (dto.SubMenu != null && dto.SubMenu.Count > 0)
            {
                foreach(var subMenu in dto.SubMenu)
                {
                    navItem.MenuItems.Add(CreateNavItem(subMenu));
                }
            }

            return navItem;
        }

        private Type GetPageType(string tag)
        {
            return tag switch
            {
                "InicioPage" => typeof(InicioPage),
                "ArchivosPage" => typeof(ArchivosPage),
                "PlataformasPage" => typeof(PlataformasPage),
                "PlataformasIntPage" => typeof(PlataformasIntPage),
                "CatalogosPage" => typeof(CatalogosPage),
                "AmbientesPage" => typeof(CatalogoViewPage),
                "DependenciasPage" => typeof(CatalogoViewPage),
                "EstatusPage" => typeof(CatalogoViewPage),
                "DobleFactorPage" => typeof(CatalogoViewPage),
                "TecnologiasPage" => typeof(CatalogoViewPage),
                // "UsuariosPage" => typeof(UsuariosPage),
                _ => typeof(InicioPage)
            };
        }

        private void NavigationMenu_SelectionChanged(NavigationView sender, NavigationViewSelectionChangedEventArgs args)
        {
            if (args.SelectedItem is NavigationViewItem selectedItem)
            {
                //if (selectedItem.MenuItems.Count > 0) return;

                string tag = selectedItem.Tag?.ToString();
                if (string.IsNullOrEmpty(tag)) return;

                Type pageType = GetPageType(tag);

                if (contentPage.CurrentSourcePageType == null || contentPage.CurrentSourcePageType.Name != tag)
                {
                    contentPage.Navigate(pageType, tag, args.RecommendedNavigationTransitionInfo);
                }
            }
        }

        private void contentPage_Navigated(object sender, NavigationEventArgs e)
        {
            App.MainWindowInstance?.UpdateBackButtonVisibility();
        }
        #endregion
    }
}
