using System.Windows;
using System.Windows.Media;

namespace WorkHours7;

public static class Constants
{
    public static readonly SolidColorBrush AccentBrush = (SolidColorBrush)Application.Current.Resources["AccentBrush"];
    public static readonly SolidColorBrush AlertBrush = (SolidColorBrush)Application.Current.Resources["AlertBrush"];
    public static readonly SolidColorBrush DefaultForeground = (SolidColorBrush)Application.Current.Resources["DefaultForeground"];
    public static readonly TimeSpan FullDayTime = TimeSpan.FromHours(8);
    public static readonly TimeSpan PartTime = TimeSpan.FromHours(4);
    public static readonly SolidColorBrush SpecialBrush = (SolidColorBrush)Application.Current.Resources["SpecialBrush"];
}