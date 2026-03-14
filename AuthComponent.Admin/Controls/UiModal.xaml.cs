using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using System;
using System.Threading.Tasks;

namespace AuthComponent.Admin.Controls
{
    public sealed partial class UiModal : UserControl
    {
        private ContentDialog dialog;

        public UiModal()
        {
            InitializeComponent();
        }

        public string Title
        {
            get => (string)GetValue(TitleProperty);
            set => SetValue(TitleProperty, value);
        }
        public static readonly DependencyProperty TitleProperty =
            DependencyProperty.Register("Title", typeof(string), typeof(UiModal), new PropertyMetadata("Detalles"));

        public object ContentModal
        {
            get => (object)GetValue(ContentModalProperty);
            set => SetValue(ContentModalProperty, value);
        }
        public static readonly DependencyProperty ContentModalProperty =
            DependencyProperty.Register("ContentModal", typeof(object), typeof(UiModal), new PropertyMetadata(null));

        public async Task<ContentDialogResult> OpenModal()
        {
            this.dialog = new ContentDialog
            {
                Content = this,
                VerticalContentAlignment = VerticalAlignment.Stretch,
                HorizontalContentAlignment = HorizontalAlignment.Stretch,
                Style = (Style)Application.Current.Resources["DefaultContentDialogStyle"],
                XamlRoot = this.XamlRoot
            };

            dialog.Resources["ContentDialogPadding"] = new Thickness(0);

            return await dialog.ShowAsync();
        }

        public void CloseModal()
        {
            if (this.dialog != null)
            {
                this.dialog.Hide();
                this.dialog = null;
            }
        }

        private void OnCloseClick(object sender, RoutedEventArgs e)
        {
            CloseModal();
        }
    }
}