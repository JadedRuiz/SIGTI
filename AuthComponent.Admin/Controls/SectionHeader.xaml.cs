using AuthComponent.Shared.DTOs;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using System.Collections.Generic;

namespace AuthComponent.Admin.Controls
{
    public sealed partial class SectionHeader : UserControl
    {
        public SectionHeader()
        {
            InitializeComponent();
        }

        public static readonly DependencyProperty TitleProperty = DependencyProperty.Register(
            nameof(Title), typeof(string), typeof(SectionHeader),
            new PropertyMetadata(string.Empty, (d, e) => 
            ((SectionHeader)d).TitleLabel.Text = e.NewValue as string));

        public string Title
        {
            get => (string)GetValue(TitleProperty);
            set => SetValue(TitleProperty, value);
        }


        public static readonly DependencyProperty SubItemsProperty = DependencyProperty.Register(
            nameof(SubItems), typeof(List<MenuDto>), typeof(SectionHeader),
            new PropertyMetadata(null, (d, e) =>
                ((SectionHeader)d).SubMenuGrid.ItemsSource = e.NewValue as List<MenuDto>));

        public List<MenuDto> SubItems
        {
            get => (List<MenuDto>)GetValue(SubItemsProperty);
            set => SetValue(SubItemsProperty, value);
        }

        public void SubMenuGrid_ItemClick(object sender, ItemClickEventArgs e)
        {
            if (e.ClickedItem is MenuDto clickedItem)
            {
                AuthComponent.Admin.Pages.Layout.Current?.NavigateFromCard(clickedItem.Tag);
            }
        }
    }
}
