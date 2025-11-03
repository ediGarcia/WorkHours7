using System.Globalization;
using System.Windows.Data;

namespace WorkHours7.Converters;

public class DateTimeToBrushConverter : IValueConverter
{
    #region Convert
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
    {
        if (value is not DateTime dateTime)
            return Constants.DefaultForeground;

        return dateTime switch
        {
            { Day: 1, Month: 5 } /* QWxleA== */ or { Month: 12, Day: 12 } /* TWlyZWxh */ => Constants.SpecialBrush,
            { DayOfWeek: DayOfWeek.Saturday or DayOfWeek.Sunday } => Constants.AccentBrush,
            _ => Constants.DefaultForeground
        };
    }
    #endregion

    #region ConvertBack
    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture) =>
        throw new NotImplementedException();
    #endregion
}