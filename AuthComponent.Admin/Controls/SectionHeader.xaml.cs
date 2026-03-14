using AuthComponent.Shared.DTOs;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Input;
using Microsoft.UI.Xaml.Media;
using System.Collections.Generic;
using System.Collections.ObjectModel;

namespace AuthComponent.Admin.Controls
{
    public sealed partial class SectionHeader : UserControl
    {
        public SectionHeader()
        {
            InitializeComponent();
            MenuItems = new ObservableCollection<MenuDto>();
        }

        // =============================
        // Title
        // =============================
        public static readonly DependencyProperty TitleProperty =
            DependencyProperty.Register(
                nameof(Title),
                typeof(string),
                typeof(SectionHeader),
                new PropertyMetadata(string.Empty, (d, e) =>
                {
                    ((SectionHeader)d).TitleLabel.Text = e.NewValue as string;
                }));

        public string Title
        {
            get => (string)GetValue(TitleProperty);
            set => SetValue(TitleProperty, value);
        }

        // =============================
        // Items
        // =============================
        public static readonly DependencyProperty SubItemsProperty =
            DependencyProperty.Register(
                nameof(SubItems),
                typeof(List<MenuDto>),
                typeof(SectionHeader),
                new PropertyMetadata(null, OnSubItemsChanged));

        public List<MenuDto> SubItems
        {
            get => (List<MenuDto>)GetValue(SubItemsProperty);
            set => SetValue(SubItemsProperty, value);
        }

        public ObservableCollection<MenuDto> MenuItems { get; set; }

        private static void OnSubItemsChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            var control = (SectionHeader)d;

            control.MenuItems.Clear();

            if (e.NewValue is List<MenuDto> newItems)
            {
                foreach (var item in newItems)
                {
                    control.MenuItems.Add(item);
                }
            }
        }

        // =============================
        // VISUAL EFFECTS
        // =============================

        private Brush GetBrush(string resourceKey)
        {
            var resource = Application.Current.Resources[resourceKey];

            if (resource is Brush brush)
                return brush;

            if (resource is Windows.UI.Color color)
                return new SolidColorBrush(color);

            return null;
        }

        private void Card_PointerEntered(object sender, PointerRoutedEventArgs e)
        {
            if (sender is Border border)
            {
                border.BorderBrush = GetBrush("LightGuindaColor");
            }
        }

        private void Card_PointerExited(object sender, PointerRoutedEventArgs e)
        {
            if (sender is Border border)
            {
                border.BorderBrush = GetBrush("BorderColor");

                if (border.RenderTransform is ScaleTransform scale)
                {
                    scale.ScaleX = 1;
                    scale.ScaleY = 1;
                }
            }
        }

        private void Card_PointerPressed(object sender, PointerRoutedEventArgs e)
        {
            if (sender is Border border &&
                border.RenderTransform is ScaleTransform scale)
            {
                scale.ScaleX = 0.97;
                scale.ScaleY = 0.97;
            }
        }

        private void Card_PointerReleased(object sender, PointerRoutedEventArgs e)
        {
            if (sender is Border border &&
                border.RenderTransform is ScaleTransform scale)
            {
                scale.ScaleX = 1;
                scale.ScaleY = 1;
            }
        }

        private void Card_Tapped(object sender, TappedRoutedEventArgs e)
        {
            if (sender is Border border &&
                border.Tag is MenuDto clickedItem)
            {
                AuthComponent.Admin.Pages.Layout.Current?
                    .NavigateFromCard(clickedItem.Tag);
            }
        }
    }
}