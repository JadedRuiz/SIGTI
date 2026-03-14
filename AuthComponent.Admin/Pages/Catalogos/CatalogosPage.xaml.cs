using AuthComponent.Admin.Core.Guard;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using System.Linq;

namespace AuthComponent.Admin.Pages.Catalogos;

public sealed partial class CatalogosPage : Page
{
    public CatalogosPage()
    {
        InitializeComponent();
        this.Loaded += CatalogosPage_Loaded;
    }

    private void CatalogosPage_Loaded(object sender, RoutedEventArgs e)
    {
        if (SessionManager.CurrentUser?.Menu == null) return;

        var data = SessionManager.CurrentUser.Menu.FirstOrDefault(m => m.Tag == "CatalogosPage");

        if (data != null)
        {
            Header.Title = data.Title;
            Header.SubItems = data.SubMenu;
        }
    }
}
