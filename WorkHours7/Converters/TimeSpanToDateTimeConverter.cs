using System.Globalization;
using System.Windows.Data;

namespace WorkHours7.Converters;

public class TimeSpanToDateTimeConverter : IValueConverter
{
    #region Convert
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
    {
        if (value is TimeSpan timeSpan)
            return DateTime.Today.Add(timeSpan);

        throw new ArgumentException($"The {nameof(TimeSpanToDateTimeConverter)} only accepts a {nameof(TimeSpan)} value.");
    }
    #endregion

    #region ConvertBack
    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture) =>
        value is DateTime dateTime
            ? dateTime.TimeOfDay
            : TimeSpan.Zero;
    #endregion
}