using AuthComponent.Admin.Controls;
using AuthComponent.Admin.Core.Interfaces;
using AuthComponent.Admin.ViewModels;
using AuthComponent.Shared.DTOs;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Navigation;
using System;
using System.Threading.Tasks;

namespace AuthComponent.Admin.Pages.Forms
{
    public sealed partial class NuevaPlataforma : Page
    {
        public NuevaPlataformaViewModel ViewModel { get; }
        private readonly ICatalogoService _catalogoService;

        public NuevaPlataforma()
        {
            InitializeComponent();

            var app = (App)Application.Current;
            _catalogoService = app.Services.GetRequiredService<ICatalogoService>();
            ViewModel = new NuevaPlataformaViewModel(_catalogoService);

            this.DataContext = ViewModel;
        }

        protected override async void OnNavigatedTo(NavigationEventArgs e)
        {
            base.OnNavigatedTo(e);
            await ViewModel.LoadDataCommand.ExecuteAsync(null);
        }

        private void AutoSuggestBox_TextChanged(AutoSuggestBox sender, AutoSuggestBoxTextChangedEventArgs args)
        {
            if (args.Reason == AutoSuggestionBoxTextChangeReason.UserInput)
            {
                ViewModel.FilterLenguajesCommand.Execute(sender.Text);
            }
        }

        private void AutoSuggestBox_SuggestionChosen(AutoSuggestBox sender, AutoSuggestBoxSuggestionChosenEventArgs args)
        {
            if (args.SelectedItem is LenguajeDto lenguaje)
            {
                ViewModel.AddLenguajeCommand.Execute(lenguaje);
                sender.Text = string.Empty;
            }
        }

        private async void AutoSuggestBox_QuerySubmitted(AutoSuggestBox sender, AutoSuggestBoxQuerySubmittedEventArgs args)
        {
            if (args.ChosenSuggestion != null) return;

            await ShowAddTechnologyDialogAsync(args.QueryText);

            sender.Text = string.Empty;
        }

        private async Task ShowAddTechnologyDialogAsync(string nombrePrellenado)
        {
            var customContent = new AddTecnologiaControl(nombrePrellenado);

            ContentDialog dialog = new ContentDialog
            {
                XamlRoot = this.XamlRoot,
                Style = Application.Current.Resources["DefaultContentDialogStyle"] as Style,
                Title = "Agregar Nueva Tecnología",
                PrimaryButtonText = "Guardar",
                CloseButtonText = "Cancelar",
                DefaultButton = ContentDialogButton.Primary,
                Content = customContent
            };

            var result = await dialog.ShowAsync();

            if (result == ContentDialogResult.Primary)
            {
                var nuevaTecnologia = await customContent.GetNuevoLenguaje();
                ViewModel.AddLenguajeCommand.Execute(nuevaTecnologia);
                ViewModel.CatalogoLenguajes.Add(nuevaTecnologia);
            }
        }
    }
}