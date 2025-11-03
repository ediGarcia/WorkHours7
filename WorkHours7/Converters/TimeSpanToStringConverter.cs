using System.Globalization;
using System.Windows.Data;

namespace WorkHours7.Converters;

public class TimeSpanToStringConverter : IValueConverter
{
    #region Property

    /// <summary>
    /// Gets or sets whether the time should be represented as a decimal value representing the total hours.
    /// </summary>
    public bool FormatAsDecimal { get; set; }

    /// <summary>
    /// Gets or sets whether to show a positive sign for positive time spans.
    /// </summary>
    public bool ShowPositiveSign { get; set; } = true;

    #endregion

    #region Convert
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
    {
        TimeSpan timeSpan = (TimeSpan)value;
        string positiveSign = ShowPositiveSign ? "+" : "";

        return FormatAsDecimal
            ? timeSpan.TotalHours.ToString("#0.00")
            : $"{(timeSpan >= TimeSpan.Zero ? positiveSign : "-")}{(int)Math.Abs(timeSpan.TotalHours):00}:{timeSpan:mm}";
    }
    #endregion

    #region ConvertBack
    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture) =>
        TimeSpan.TryParseExact(value as string, @"hh\:mm", CultureInfo.InvariantCulture, out TimeSpan result)
            ? result
            : TimeSpan.Zero;
    #endregion
}