using System.Windows;
using System.Windows.Controls;

namespace WorkHours7.Controls;

public class RoundedButton : Button
{
    #region Properties

    /// <summary>
    /// Gets or sets the value that represents the degree to which the corners of a <see cref="Border"/> are rounded.
    /// </summary>
    public CornerRadius CornerRadius
    {
        get => (CornerRadius)GetValue(CornerRadiusProperty);
        set => SetValue(CornerRadiusProperty, value);
    }

    public static readonly DependencyProperty CornerRadiusProperty =
        DependencyProperty.Register(
            nameof(CornerRadius),
            typeof(CornerRadius),
            typeof(RoundedButton),
            new FrameworkPropertyMetadata(
                new CornerRadius(5),
                FrameworkPropertyMetadataOptions.AffectsRender));

    #endregion
}