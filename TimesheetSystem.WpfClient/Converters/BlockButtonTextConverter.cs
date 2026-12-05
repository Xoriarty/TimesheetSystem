using System;
using System.Globalization;
using System.Windows.Data;

namespace TimesheetSystem.WpfClient.Converters
{
    public class BlockButtonTextConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            bool isBlocked = (bool)value;
            return isBlocked ? "Разблокировать" : "Заблокировать";
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}