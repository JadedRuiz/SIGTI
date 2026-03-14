using Microsoft.UI;
using Microsoft.UI.Xaml.Data;
using Microsoft.UI.Xaml.Media;
using System;

namespace AuthComponent.Admin.Core.Converters
{
    public class HexToBrushConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, string language)
        {
            try
            {
                if (value is not string hex || string.IsNullOrEmpty(hex))
                    return new SolidColorBrush(Colors.Transparent);
                hex = hex.Replace("#", "");
                var color = ColorHelper.FromArgb(255,
                    System.Convert.ToByte(hex.Substring(0, 2), 16),
                    System.Convert.ToByte(hex.Substring(2, 2), 16),
                    System.Convert.ToByte(hex.Substring(4, 2), 16));
                return new SolidColorBrush(color);
            }
            catch { return new SolidColorBrush(Colors.Transparent); }
        }
        public object ConvertBack(object value, Type targetType, object parameter, string language)
            => throw new NotImplementedException();
    }
}
