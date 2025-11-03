using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;

namespace WorkHours7.Controls;

public class RoundedToggleButton : ToggleButton
{
    #region Property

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
            typeof(RoundedToggleButton),
            new FrameworkPropertyMetadata(
                new CornerRadius(5),
                FrameworkPropertyMetadataOptions.AffectsRender));

    #endregion
}