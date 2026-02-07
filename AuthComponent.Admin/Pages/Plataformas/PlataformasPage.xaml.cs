using AuthComponent.Admin.Core.Guard;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using System.Linq;

namespace AuthComponent.Admin.Pages.Plataformas
{
    public sealed partial class PlataformasPage : Page
    {
        public PlataformasPage()
        {
            InitializeComponent();
            this.Loaded += PlataformasPage_Loaded;
        }

        private void PlataformasPage_Loaded(object sender, RoutedEventArgs e)
        {
            if (SessionManager.CurrentUser?.Menu == null) return;

            var data = SessionManager.CurrentUser.Menu.FirstOrDefault(m => m.Tag == "PlataformasPage");

            if (data != null)
            {
                Header.Title = data.Title;
                Header.SubItems = data.SubMenu;
            }
        }
    }
}
