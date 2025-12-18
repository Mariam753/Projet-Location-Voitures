using System;
using System.Globalization;
using System.Windows.Data;

namespace CarRental.BackOffice.Wpf.Converters
{
    public class BoolToAvailabilityConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is bool isAvailable)
                return isAvailable ? "Disponible" : "Non disponible";
            return "Inconnu";
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}