using Microsoft.UI;
using Microsoft.UI.Xaml.Data;
using Microsoft.UI.Xaml.Media;
using System;

namespace AuthComponent.Admin.Core.Converters
{
    public class HexColorToColorConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, string language)
        {
            try
            {
                if (value is not string hex || string.IsNullOrEmpty(hex))
                    return Colors.Transparent; 
                hex = hex.Replace("#", "");
                return ColorHelper.FromArgb(255,
                    System.Convert.ToByte(hex.Substring(0, 2), 16),
                    System.Convert.ToByte(hex.Substring(2, 2), 16),
                    System.Convert.ToByte(hex.Substring(4, 2), 16));
            }
            catch { return Colors.Transparent; }
        }
        public object ConvertBack(object value, Type targetType, object parameter, string language)
            => throw new NotImplementedException();
    }
}