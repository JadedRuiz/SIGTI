using CommunityToolkit.WinUI.Helpers;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Media;

namespace AuthComponent.Admin.Controls
{
    public sealed partial class UiAlert : UserControl
    {
        public enum AlertVariant { Success, Warning, Error, Info }

        public UiAlert() => InitializeComponent();

        // Propiedad para abrir/cerrar (isOpen)
        public static readonly DependencyProperty IsOpenProperty = DependencyProperty.Register(
            nameof(IsOpen), typeof(bool), typeof(UiAlert), new PropertyMetadata(false, OnIsOpenChanged));

        public bool IsOpen { get => (bool)GetValue(IsOpenProperty); set => SetValue(IsOpenProperty, value); }

        // Propiedad para el mensaje
        public static readonly DependencyProperty MessageProperty = DependencyProperty.Register(
            nameof(Message), typeof(string), typeof(UiAlert), new PropertyMetadata(string.Empty, (d, e) => (d as UiAlert).MessageText.Text = e.NewValue as string));

        public string Message { get => (string)GetValue(MessageProperty); set => SetValue(MessageProperty, value); }

        // Propiedad para la variante
        public static readonly DependencyProperty VariantProperty = DependencyProperty.Register(
            nameof(Variant), typeof(AlertVariant), typeof(UiAlert), new PropertyMetadata(AlertVariant.Info, (d, e) => (d as UiAlert).ApplyVariant()));

        public AlertVariant Variant { get => (AlertVariant)GetValue(VariantProperty); set => SetValue(VariantProperty, value); }

        private static void OnIsOpenChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            var control = (UiAlert)d;
            VisualStateManager.GoToState(control, (bool)e.NewValue ? "Visible" : "Collapsed", true);
        }

        private void ApplyVariant()
        {
            switch (Variant)
            {
                case AlertVariant.Success:
                    SetUI("#E3F1E3", "#077D55", "\uE73E", "Éxito"); // CheckMark
                    break;
                case AlertVariant.Warning:
                    SetUI("#FCE781", "#6A5723", "\uE7BA", "Advertencia"); // Warning
                    break;
                case AlertVariant.Error:
                    SetUI("#FDEDD8", "#F25D27", "\uEA39", "Error"); // ErrorBadge
                    break;
                case AlertVariant.Info:
                    SetUI("#E9F2FA", "#3B6BB3", "\uE946", "Información"); // Info
                    break;
            }
        }

        private void SetUI(string bg, string fg, string glyph, string defTitle)
        {
            var colorBg = ColorHelper.ToColor(bg);
            var colorFg = ColorHelper.ToColor(fg);
            BackgroundBorder.Background = new SolidColorBrush(colorBg);
            BackgroundBorder.BorderBrush = new SolidColorBrush(colorFg) { Opacity = 0.2 };
            StateIcon.Foreground = TitleText.Foreground = MessageText.Foreground = new SolidColorBrush(colorFg);
            StateIcon.Glyph = glyph;
            TitleText.Text = defTitle + ":";
        }

        private void Close_Click(object sender, RoutedEventArgs e) => IsOpen = false;
    }
}