using AuthComponent.Admin.Core.Extensions;
using AuthComponent.Admin.Core.Guard;
using AuthComponent.Admin.Core.Interfaces;
using AuthComponent.Admin.Pages.Forms;
using AuthComponent.Admin.ViewModels.Catalogos;
using AuthComponent.Shared.Constants;
using AuthComponent.Shared.DTOs;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Navigation;
using System;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;

namespace AuthComponent.Admin.Pages.Catalogos;
public sealed partial class CatalogoViewPage : Page
{
    public CatalogoViewModel ViewModel { get; set; }
    public string? ReceivedTag { get; private set; }
    private readonly ICatalogoService _catalogoService; 

    public CatalogoViewPage()
    {
        InitializeComponent();

        var app = (App)Application.Current;
        _catalogoService = app.Services.GetRequiredService<ICatalogoService>();
        ViewModel = new CatalogoViewModel(_catalogoService);
    }

    private void AddButton_Click(object sender, RoutedEventArgs e)
    {
        openForm();
    }

    private void ListView_ItemClick(object sender, ItemClickEventArgs e)
    {
        var item = e.ClickedItem as CatalogosDto;
        openForm(item);
    }

    private void AutoSuggestBox_QuerySubmitted(AutoSuggestBox sender, AutoSuggestBoxQuerySubmittedEventArgs args)
    {
        ViewModel.BusquedaActiveCommand.Execute(null);
        ViewModel.SearchText = args.QueryText;
        ViewModel.SearchCommand.Execute(null);
    }

    protected override void OnNavigatedTo(NavigationEventArgs e)
    {
        base.OnNavigatedTo(e);

        if (e.Parameter is string tag)
        {
            ReceivedTag = tag;
            LoadData(tag);
        }
    }

    private async void LoadData(string tag)
    {
        if (SessionManager.CurrentUser?.Menu == null) return;

        var parentData = SessionManager.CurrentUser.Menu.FirstOrDefault(m => m.Tag == "CatalogosPage");
        if (parentData != null && parentData.SubMenu != null)
        {
            var pageData = parentData.SubMenu.FirstOrDefault(s => s.Tag == tag);
            if (pageData != null)
            {
                ViewModel.Tag = tag;
                // Llenamos la cabecera con información
                ViewModel.HeaderVM.Titulo = pageData.Title;
                ViewModel.HeaderVM.Descripcion = pageData.Description;
                ViewModel.HeaderVM.Tag = pageData.Tag;
                ViewModel.HeaderVM.Documentacion = "https://learn.microsoft.com/es-es/windows/apps/design/signature-experiences/iconography#system-icons";
                ViewModel.HeaderVM.BReporte = true;

                // Cargamos catalogo tipos
                var tipos = tag.Replace("Page", "") switch
                {
                    "Estatus" => DiccionarioTipos.TipoEstatus.Map,
                    "Tecnologias" => DiccionarioTipos.TipoTecnologias.Map,
                    _ => null
                };

                if (tipos != null)
                {
                    var lista = tipos.Select(x => new ComboBox<string>
                    {
                        Value = x.Key,
                        Key = x.Value
                    }).ToList();

                    ViewModel.ComboTipos.ReplaceWith(lista);
                }
            }
        }
    }

    private void openForm(CatalogosDto? item = null)
    {
        var catalogo = ReceivedTag.Replace("Page", "");

        var title = catalogo switch
        {
            "Ambientes" => item != null ? "Editar ambiente" : "Nuevo ambiente",
            "Tecnologias" => item != null ? "Editar tecnología" : "Nueva tecnología",
            "Dependencias" => item != null ? "Editar dependencia" : "Nueva dependencia",
            "DobleFactor" => item != null ? "Editar doble factor" : "Nuevo doble factor",
            "Estatus" => item != null ? "Editar estatus" : "Nuevo estatus",
            _ => "Formulario"
        };

        var param = new CatalogoFormParams
        {
            Catalogo = catalogo,
            Item = item,
            OnGuardado = async (resultado) =>
            {
                await OnFormGuardado(resultado);
            }
        };

        Frame formFrame = new Frame();
        formFrame.Navigate(typeof(CatalogoForm), param);

        Layout.Current.OpenDrawer(
            title,
            $"Agrega o edita un registro en el catálogo de {catalogo}",
            formFrame
        );
    }

    private async Task OnFormGuardado(CatalogosDto item)
    {
        // cerrar drawer
        Layout.Current.CloseDrawer();

        // refrescar catálogo
        await ViewModel.SearchAsync();
    }
}
