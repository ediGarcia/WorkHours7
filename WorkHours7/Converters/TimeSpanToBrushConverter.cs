using System.Globalization;
using System.Windows.Data;

namespace WorkHours7.Converters;

public class TimeSpanToBrushConverter : IValueConverter
{
    #region Convert
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture) =>
        value is TimeSpan timeSpan && timeSpan >= TimeSpan.Zero
            ? Constants.AccentBrush
            : Constants.AlertBrush;
    #endregion

    #region ConvertBack
    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture) =>
        throw new NotImplementedException();
    #endregion
}