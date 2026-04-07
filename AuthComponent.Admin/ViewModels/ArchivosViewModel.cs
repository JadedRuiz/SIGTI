using AuthComponent.Admin.Core.Interfaces;
using CommunityToolkit.Mvvm.ComponentModel;

namespace AuthComponent.Admin.ViewModels
{
    public partial class ArchivosViewModel : ObservableObject
    {
        #region [Servicios, Header & Parametros]
        [ObservableProperty]
        private HeaderViewModel _headerVM;

        #endregion

        public ArchivosViewModel()
        {
            HeaderVM = new HeaderViewModel();
        }
    }
}
