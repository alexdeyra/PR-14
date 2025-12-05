using System;
using System.Globalization;
using System.Windows.Data;

namespace EF_Core.Pages
{
    public class NotNullToBoolConverter : IValueConverter
    {
        public static NotNullToBoolConverter Instance { get; } = new NotNullToBoolConverter();

        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            return value != null;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}