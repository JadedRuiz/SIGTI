using AuthComponent.Admin.ViewModels;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using System;

namespace AuthComponent.Admin.Controls
{
    public sealed partial class Header : UserControl
    {
        public Header()
        {
            InitializeComponent();
        }

        public static readonly DependencyProperty ViewModelProperty = DependencyProperty.Register(
            nameof(ViewModel),
            typeof(HeaderViewModel),
            typeof(Header),
            new PropertyMetadata(null));

        public HeaderViewModel ViewModel
        {
            get => (HeaderViewModel)GetValue(ViewModelProperty);
            set => SetValue(ViewModelProperty, value);
        }

        public bool IsStringNotNull(string? text) => !string.IsNullOrEmpty(text);

        public Uri? ConvertToUri(string? url)
        {
            if (string.IsNullOrEmpty(url)) return null;
            try
            {
                return new Uri(url);
            }
            catch
            {
                return null;
            }
        }
    }
}
