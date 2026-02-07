using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;

namespace AuthComponent.Admin.Controls
{
    public sealed partial class UiForm : UserControl
    {
        // Evento para avisar al padre que cierre el SplitView
        public event RoutedEventHandler CloseRequested;

        public UiForm()
        {
            InitializeComponent();
        }

        // Propiedades de Dependencia para Binding
        public string Title
        {
            get => (string)GetValue(TitleProperty);
            set => SetValue(TitleProperty, value);
        }
        public static readonly DependencyProperty TitleProperty =
            DependencyProperty.Register("Title", typeof(string), typeof(UiForm), new PropertyMetadata("Detalles"));

        public string Subtitle
        {
            get => (string)GetValue(SubtitleProperty);
            set => SetValue(SubtitleProperty, value);
        }
        public static readonly DependencyProperty SubtitleProperty =
            DependencyProperty.Register("Subtitle", typeof(string), typeof(UiForm), new PropertyMetadata(string.Empty));

        public object DrawerContent
        {
            get => (object)GetValue(DrawerContentProperty);
            set => SetValue(DrawerContentProperty, value);
        }
        public static readonly DependencyProperty DrawerContentProperty =
            DependencyProperty.Register("DrawerContent", typeof(object), typeof(UiForm), new PropertyMetadata(null));

        private void CloseButton_Click(object sender, RoutedEventArgs e)
        {
            CloseRequested?.Invoke(this, e);
        }

        public Visibility HasSubtitle(string subtitle) =>
            string.IsNullOrEmpty(subtitle) ? Visibility.Collapsed : Visibility.Visible;
    }
}
