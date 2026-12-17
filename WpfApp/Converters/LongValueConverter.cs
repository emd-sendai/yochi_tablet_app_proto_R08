using System.Globalization;
using System.Windows.Data;

namespace WpfApp.Converters
{
    public class LongValueConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            int digits = 0;

            if (parameter != null)
            {
                int.TryParse(parameter.ToString(), out digits);
            }

            long number = 0;

            if (value != null)
            {
                long.TryParse(value.ToString(), out number);
            }

            return number.ToString($"D{digits}", culture);
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (string.IsNullOrWhiteSpace(value?.ToString()))
            {
                return 0L;
            }

            if (long.TryParse(value.ToString(),NumberStyles.None, culture, out long result))
            {
                return result;
            }

            return Binding.DoNothing;
        }
    }
}
