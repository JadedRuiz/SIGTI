using AuthComponent.Admin.Core.Guard;
using AuthComponent.Admin.Pages;
using Microsoft.UI;
using Microsoft.UI.Windowing;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Input;
using Microsoft.UI.Xaml.Media.Animation;
using System;
using WinRT.Interop;

namespace AuthComponent.Admin
{
    public sealed partial class MainWindow : Window
    {
        private AppWindow _appWindow;
        private const int MIN_WIDTH = 800;
        private const int MIN_HEIGHT = 600;
        private const int MAX_WIDTH = 1920;
        private const int MAX_HEIGHT = 1080;
        private Pages.Layout _layoutPage;

        public MainWindow()
        {
            this.InitializeComponent();
            ExtendsContentIntoTitleBar = true;
            SetTitleBar(AppTitleBar);
            CheckSessionAndNavigate();
            ConfigureWindowSize();
        }

        private void CheckSessionAndNavigate()
        {
            if (SessionManager.IsLoggedIn)
            {
                // Si ya hay sesión, ir directo al Layout
                NavigateToLayout();
            }
            else
            {
                // Si no, ir al Login
                ContentFrame.Navigate(typeof(LoginPage), null, new Microsoft.UI.Xaml.Media.Animation.SuppressNavigationTransitionInfo());
                ContentFrame.BackStack.Clear();
                // Ocultamos los botones de atras y menú
                MenuButton.Visibility = Visibility.Collapsed;
                BackButton.Visibility = Visibility.Collapsed;
            }
        }

        // Método público para redireccionar al Layout
        public void NavigateToLayout()
        {
            _layoutPage = new Pages.Layout();
            ContentFrame.Navigate(typeof(Pages.Layout), null, new SlideNavigationTransitionInfo() { Effect = SlideNavigationTransitionEffect.FromRight });

            ContentFrame.BackStack.Clear();

            // Mostramos el botón de menú
            MenuButton.Visibility = Visibility.Visible;
            BackButton.Visibility = Visibility.Visible;

            // Controlamos si es accesible o no el botón de atrás
            UpdateBackButton();

            // Obtenemos la referencia para controlar el layout
            if (ContentFrame.Content is Pages.Layout layout)
            {
                _layoutPage = layout;
            }
        }

        // Metodo de acceso público para actualizar el Content Frame de MainWindow 
        public void NavigateToLogin()
        {
            // Limpiamos sesión por seguridad
            SessionManager.Logout();

            // Actualizamos la UI
            ContentFrame.Navigate(typeof(LoginPage), null, new SlideNavigationTransitionInfo() { Effect = SlideNavigationTransitionEffect.FromLeft });
            ContentFrame.BackStack.Clear();

            // Ocultamos elementos de navegación
            MenuButton.Visibility = Visibility.Collapsed;
            BackButton.Visibility = Visibility.Collapsed;
        }

        // Método público para actualizar la visibilidad del boton de atrás desde Layout
        public void UpdateBackButtonVisibility()
        {
            UpdateBackButton();
        }

        #region [Métodos Privados]
        // --- Lógica del Botón Atrás ---
        private void BackButton_PointerEntered(object sender, PointerRoutedEventArgs e)
        {
            AnimatedIcon.SetState(BackIcon, "PointerOver");
        }

        private void BackButton_PointerExited(object sender, PointerRoutedEventArgs e)
        {
            AnimatedIcon.SetState(BackIcon, "Normal");
        }

        // --- Lógica del Botón Menú ---
        private void MenuButton_PointerEntered(object sender, PointerRoutedEventArgs e)
        {
            AnimatedIcon.SetState(MenuIcon, "PointerOver");
        }

        private void MenuButton_PointerExited(object sender, PointerRoutedEventArgs e)
        {
            AnimatedIcon.SetState(MenuIcon, "Normal");
        }

        // Método privado para controlar el botón de Menú del Layout
        private void MenuButton_Click(object sender, RoutedEventArgs e)
        {
            AnimatedIcon.SetState(MenuIcon, "Pressed");

            if (_layoutPage != null)
            {
                _layoutPage.ToggleMenu();
            }
        }

        // Método privado para controlar el botón de Back del Layout
        private void Back_Click(object sender, RoutedEventArgs e)
        {
            AnimatedIcon.SetState(BackIcon, "Pressed");

            if (_layoutPage != null)
            {
                _layoutPage.GoBack();
            }
        }

        private void UpdateBackButton()
        {
            // Solo mostramos la flecha atrás si hay historial y si existe una sesión
            if (SessionManager.IsLoggedIn && _layoutPage != null)
            {
                BackButton.IsEnabled = _layoutPage.CanGoBack() ? true : false;
            } else
            {
                BackButton.IsEnabled = false;
            }
        }

        private AppWindow GetAppWindowForCurrentWindow()
        {
            IntPtr hWnd = WindowNative.GetWindowHandle(this);
            WindowId windowId = Win32Interop.GetWindowIdFromWindow(hWnd);
            return AppWindow.GetFromWindowId(windowId);
        }

        private void ConfigureWindowSize()
        {
            _appWindow = GetAppWindowForCurrentWindow();

            if (AppWindowTitleBar.IsCustomizationSupported())
            {
                var titleBar = _appWindow.TitleBar;
                titleBar.ExtendsContentIntoTitleBar = true;
                titleBar.PreferredHeightOption = TitleBarHeightOption.Tall;
                titleBar.ButtonBackgroundColor = Colors.Transparent;
                titleBar.ButtonInactiveBackgroundColor = Colors.Transparent;
            }

            // Configurar tamaño mínimo usando OverlappedPresenter
            OverlappedPresenter presenter = OverlappedPresenter.Create();
            presenter.PreferredMinimumWidth = MIN_WIDTH;
            presenter.PreferredMinimumHeight = MIN_HEIGHT;
            presenter.PreferredMaximumWidth = MAX_WIDTH;
            presenter.PreferredMaximumHeight = MAX_HEIGHT;


            _appWindow.SetPresenter(presenter);
        }
        #endregion
    }
}