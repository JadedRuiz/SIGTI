using AuthComponent.Admin.Controls;
using AuthComponent.Admin.Core.Guard;
using AuthComponent.Admin.Core.Interfaces;
using AuthComponent.Admin.ViewModels;
using AuthComponent.Shared.DTOs;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using System.Linq;

namespace AuthComponent.Admin.Pages.Catalogos.Archivos
{
    public sealed partial class ArchivosPage : Page
    {
        public ArchivosViewModel ViewModel { get; set; }

        private readonly IFileExplorerService _serviceFile;
        public ArchivosPage()
        {
            InitializeComponent();

            var app = (App)Application.Current;
            _serviceFile = app.Services.GetRequiredService<IFileExplorerService>();

            LoadData();
        }

        private void AbrirExplorador()
        {
            var config = new FileExplorerDto
            {
                IdPlataforma = 5,           // null = global
                IsPublic = false,
                Tipo = 0,           // Explorador completo
                Accept = new()        // Sin filtro de extensión
            };

            var explorador = new UIFileExplorer(config, _serviceFile);

            // Colocarlo en un Frame, ContentControl, o dentro de un drawer:
            contentPage.Content = explorador;
        }

        private void LoadData()
        {
            if (SessionManager.CurrentUser?.Menu == null) return;

            var pageData = SessionManager.CurrentUser.Menu.FirstOrDefault(m => m.Tag == "ArchivosPage");

            if (pageData != null)
            {
                ViewModel = new ArchivosViewModel();
                // Llenamos la cabecera con información
                ViewModel.HeaderVM.Titulo = pageData.Title;
                ViewModel.HeaderVM.Descripcion = pageData.Description;
                ViewModel.HeaderVM.Tag = pageData.Tag;
                ViewModel.HeaderVM.Documentacion = "https://learn.microsoft.com/es-es/windows/apps/design/signature-experiences/iconography#system-icons";
                ViewModel.HeaderVM.BReporte = true;

                AbrirExplorador();
            }
        }
    }
}
