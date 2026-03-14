using AuthComponent.Admin.Controls;
using AuthComponent.Admin.Core.Interfaces;
using AuthComponent.Admin.ViewModels;
using AuthComponent.Shared.DTOs;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.UI;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Data;
using Microsoft.UI.Xaml.Media;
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

        //private void AutoSuggestBox_TextChanged(AutoSuggestBox sender, AutoSuggestBoxTextChangedEventArgs args)
        //{
        //    if (args.Reason == AutoSuggestionBoxTextChangeReason.UserInput)
        //    {
        //        ViewModel.FilterLenguajesCommand.Execute(sender.Text);

        //        if (string.IsNullOrEmpty(sender.Text))
        //        {
        //            sender.IsSuggestionListOpen = true;
        //        }
        //    }
        //}

        //private void AutoSuggestBox_SuggestionChosen(AutoSuggestBox sender, AutoSuggestBoxSuggestionChosenEventArgs args)
        //{
        //    if (args.SelectedItem is CatalogosDto lenguaje)
        //    {
        //        ViewModel.AddLenguajeCommand.Execute(lenguaje);
        //        sender.Text = string.Empty;
        //    }
        //}

        //private async void AutoSuggestBox_QuerySubmitted(AutoSuggestBox sender, AutoSuggestBoxQuerySubmittedEventArgs args)
        //{
        //    ViewModel.LenguajeSearchText = string.Empty;

        //    if (args.ChosenSuggestion != null) return;

        //    await NuevoLenguage(args.QueryText);

        //    sender.Text = string.Empty;
        //}

        //private void AutoSuggestBox_GotFocus(object sender, RoutedEventArgs e)
        //{
        //    var asb = (AutoSuggestBox)sender;
        //    ViewModel.FilterLenguajesCommand.Execute(asb.Text);
        //    asb.IsSuggestionListOpen = true;
        //}

        //private async Task NuevoLenguage(string nombrePrellenado)
        //{
        //    var _params = new CatalogoFormParams { Catalogo = "Tecnologias" };
        //    var formularioHijo = new CatalogoForm(_params);

        //    UiModal modal = new UiModal
        //    {
        //        Title = "Nuevo Lenguaje",
        //        ContentModal = formularioHijo
        //    };

        //    formularioHijo.OnGuardado += (s, resultado) =>
        //    {
        //        modal.CloseModal();
        //        ViewModel.AddLenguajeCommand.Execute(resultado);
        //    };

        //    modal.XamlRoot = this.Content.XamlRoot;
        //    await modal.OpenModal();
        //}
    }
}