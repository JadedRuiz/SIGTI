using AuthComponent.Admin.Controls;
using AuthComponent.Admin.Core.Interfaces;
using AuthComponent.Shared.DTOs;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using System;
using System.Threading.Tasks;

namespace AuthComponent.Admin.Pages
{
    public sealed partial class LoginPage : Page
    {
        private readonly IConfiguration _configuration;
        private readonly IAuthService _authService;

        public LoginPage()
        {
            this.InitializeComponent();

            // Resolvemos las dependencias desde el contenedor global de la App
            var app = (App)Application.Current;
            _configuration = app.Services.GetRequiredService<IConfiguration>();
            _authService = app.Services.GetRequiredService<IAuthService>();

            EnableButton();
        }

        private void OnInputChanged(object sender, RoutedEventArgs e)
        {
            BtnLogin.IsEnabled = ValidateInputs();
        }

        private void EnableButton()
        {
            if (TxtUser is null || TxtPass is null || BtnLogin is null) return;
            BtnLogin.IsEnabled = ValidateInputs();
        }

        private bool ValidateInputs()
        {
            return !string.IsNullOrWhiteSpace(TxtUser.Text) &&
                   !string.IsNullOrWhiteSpace(TxtPass.Password);
        }

        private async void LoginButton_Click(object sender, RoutedEventArgs e)
        {
            if (!ValidateInputs()) return;

            BtnLogin.IsEnabled = false;
            BtnLoginText.Visibility = Visibility.Collapsed;
            LoadingRing.IsActive = true;
            LoadingRing.Visibility = Visibility.Visible;
            SuccessIcon.Visibility = Visibility.Collapsed;
            LoginAlert.IsOpen = false;

            var request = new LoginRequest
            {
                Usuario = TxtUser.Text,
                Password = TxtPass.Password,
                AppKey = _configuration["AppSettings:AppKey"],
                PlatAuthId = _configuration.GetValue<int>("AppSettings:PlatAuthId"),
                Tipo = "AppAdmin"
            };

            var (success, mensaje) = await _authService.LoginAsync(request);

            if (success)
            {
                LoginAlert.IsOpen = false;
                LoadingRing.IsActive = false;
                LoadingRing.Visibility = Visibility.Collapsed;
                SuccessIcon.Visibility = Visibility.Visible;

                await Task.Delay(TimeSpan.FromSeconds(2));

                App.MainWindowInstance.NavigateToLayout();
            }
            else
            {
                LoadingRing.IsActive = false;
                LoadingRing.Visibility = Visibility.Collapsed;
                BtnLoginText.Visibility = Visibility.Visible;

                LoginAlert.Message = mensaje;
                LoginAlert.Variant = UiAlert.AlertVariant.Warning;
                LoginAlert.IsOpen = true;

                BtnLogin.IsEnabled = true;
            }
        }
    }
}