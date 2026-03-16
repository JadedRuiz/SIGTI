using Microsoft.UI.Xaml.Data;
using System;

namespace AuthComponent.Admin.Core.Converters
{
    public class ActiveToStringConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, string language)
        {
            return value is bool active && active
                ? "Si"
                : "No";
        }

        public object ConvertBack(object value, Type targetType, object parameter, string language)
            => throw new NotImplementedException();
    }
}