using HelperExtensions;
using HelperMethods;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace WorkHours7.Controls;

/// <summary>
/// Interaction logic for TimePicker.xaml
/// </summary>
public partial class TimePicker : UserControl
{
    #region Properties

    /// <summary>
    /// Gets or sets the corner radius of the control.
    /// </summary>
    public CornerRadius CornerRadius
    {
        get => (CornerRadius)GetValue(CornerRadiusProperty);
        set => SetValue(CornerRadiusProperty, value);
    }

    /// <summary>
    /// Gets or sets the maximum time that can be selected.
    /// </summary>
    public TimeSpan Maximum
    {
        get => (TimeSpan)GetValue(MaximumProperty);
        set => SetValue(MaximumProperty, value);
    }

    /// <summary>
    /// Gets or sets the minimum time that can be selected.
    /// </summary>
    public TimeSpan Minimum
    {
        get => (TimeSpan)GetValue(MinimumProperty);
        set => SetValue(MinimumProperty, value);
    }

    /// <summary>
    /// Gets or sets the currently selected time.
    /// </summary>
    public TimeSpan Value
    {
        get => (TimeSpan)GetValue(ValueProperty);
        set => SetValue(ValueProperty, value);
    }

    public static readonly DependencyProperty CornerRadiusProperty =
        DependencyProperty.Register(
            nameof(CornerRadius),
            typeof(CornerRadius),
            typeof(TimePicker),
            new FrameworkPropertyMetadata(
                new CornerRadius(5),
                FrameworkPropertyMetadataOptions.AffectsRender));

    public static readonly DependencyProperty MaximumProperty =
        DependencyProperty.Register(
            nameof(Maximum),
            typeof(TimeSpan),
            typeof(TimePicker),
            new FrameworkPropertyMetadata(
                new TimeSpan(23, 59, 0),
                FrameworkPropertyMetadataOptions.AffectsRender | FrameworkPropertyMetadataOptions.BindsTwoWayByDefault,
                BoundsChangedCallback));

    public static readonly DependencyProperty MinimumProperty =
        DependencyProperty.Register(
            nameof(Minimum),
            typeof(TimeSpan),
            typeof(TimePicker),
            new FrameworkPropertyMetadata(
                TimeSpan.Zero,
                FrameworkPropertyMetadataOptions.AffectsRender | FrameworkPropertyMetadataOptions.BindsTwoWayByDefault,
                BoundsChangedCallback));

    public static readonly DependencyProperty ValueProperty =
        DependencyProperty.Register(
            nameof(Value),
            typeof(TimeSpan),
            typeof(TimePicker),
            new FrameworkPropertyMetadata(
                DateTimeMethods.RemoveSeconds(DateTime.Now.TimeOfDay),
                FrameworkPropertyMetadataOptions.AffectsRender | FrameworkPropertyMetadataOptions.BindsTwoWayByDefault,
                ValueChangedCallback,
                CoerceValueCallback));

    #endregion

    public TimePicker() =>
        InitializeComponent();

    #region Events

    #region TimePicker_OnLostFocus
    /// <summary>
    /// Updates the Value property when the user leaves the control.
    /// </summary>
    /// <param name="sender"></param>
    /// <param name="e"></param>
    private void TimePicker_OnLostFocus(object sender, RoutedEventArgs e)
    {
        int hours = Int32.TryParse(TxbHours.Text, out int value) ? value : 0;
        int minutes = Int32.TryParse(TxbMinutes.Text, out value) ? value : 0;
        TimeSpan newValue = new(hours, minutes, 0);

        Value = newValue;

        if (Value != newValue)
            UpdateTextBoxes();
    }
    #endregion

    #region BoundsChangedCallback
    /// <summary>
    /// Coerces the Value property when the Minimum or Maximum properties change.
    /// </summary>
    /// <param name="d"></param>
    /// <param name="e"></param>
    private static void BoundsChangedCallback(DependencyObject d, DependencyPropertyChangedEventArgs e) =>
        d.CoerceValue(ValueProperty);
    #endregion

    #region CoerceValueCallback
    /// <summary>
    /// Coerces the Value property to be within the Minimum and Maximum bounds.
    /// </summary>
    /// <param name="d"></param>
    /// <param name="baseValue"></param>
    /// <returns></returns>
    private static object CoerceValueCallback(DependencyObject d, object baseValue)
    {
        TimePicker timePicker = (TimePicker)d;
        TimeSpan newValue = (TimeSpan)baseValue;

        return DateTimeMethods.Max(DateTimeMethods.Min(newValue, timePicker.Maximum), timePicker.Minimum);
    }
    #endregion

    #region TextBox_OnGotFocus
    /// <summary>
    /// Selects all text in the TextBox when it receives focus.
    /// </summary>
    /// <param name="sender"></param>
    /// <param name="e"></param>
    private void TextBox_OnGotFocus(object sender, RoutedEventArgs e) =>
        ((TextBox)sender).SelectAll();
    #endregion

    #region TextBox_OnPreviewMouseLeftButtonDown
    /// <summary>
    /// Prevents the TextBox from changing the selection position when clicked, allowing the GotFocus event to select all text.
    /// </summary>
    /// <param name="sender"></param>
    /// <param name="e"></param>
    private void TextBox_OnPreviewMouseLeftButtonDown(object sender, MouseButtonEventArgs e)
    {
        TextBox textBox = (TextBox)sender;

        if (!textBox.IsKeyboardFocusWithin)
        {
            textBox.Focus();
            e.Handled = true;
        }
    }
    #endregion

    #region TxbHours_OnPasting
    /// <summary>
    /// Allows only valid numeric input for the hours TextBox when pasting.
    /// </summary>
    /// <param name="sender"></param>
    /// <param name="e"></param>
    private void TxbHours_OnPasting(object sender, DataObjectPastingEventArgs e)
    {
        if (e.DataObject.GetData(typeof(string)) is not string text
            || !ValidateNumericValue((TextBox)sender, text, 23))
            e.CancelCommand();
    }
    #endregion

    #region TxbHours_OnPreviewKeyDown
    /// <summary>
    /// Increments or decrements the hours when the up or down arrow keys are pressed.
    /// </summary>
    /// <param name="sender"></param>
    /// <param name="e"></param>
    private void TxbHours_OnPreviewKeyDown(object sender, KeyEventArgs e)
    {
        switch (e.Key)
        {
            case Key.Up:
                Value = Value.AddHours(1);
                e.Handled = true;
                break;

            case Key.Down:
                Value = Value.AddHours(-1);
                e.Handled = true;
                break;
        }
    }
    #endregion

    #region TxbHours_OnPreviewMouseWheel
    /// <summary>
    /// Increments or decrements the hours when the mouse wheel is scrolled.
    /// </summary>
    /// <param name="sender"></param>
    /// <param name="e"></param>
    private void TxbHours_OnPreviewMouseWheel(object sender, MouseWheelEventArgs e)
    {
        if (e.Delta > 0)
            Value = Value.AddHours(1);
        else if (e.Delta < 0)
            Value = Value.AddHours(-1);
    }
    #endregion

    #region TxbHours_OnPreviewTextInput
    /// <summary>
    /// Allows only valid numeric input for the hours TextBox.
    /// </summary>
    /// <param name="sender"></param>
    /// <param name="e"></param>
    private void TxbHours_OnPreviewTextInput(object sender, TextCompositionEventArgs e) =>
        e.Handled = !ValidateNumericValue((TextBox)sender, e.Text, 23);
    #endregion

    #region TxbMinutes_OnPasting
    /// <summary>
    /// Allows only valid numeric input for the minutes TextBox when pasting.
    /// </summary>
    /// <param name="sender"></param>
    /// <param name="e"></param>
    private void TxbMinutes_OnPasting(object sender, DataObjectPastingEventArgs e)
    {
        if (e.DataObject.GetData(typeof(string)) is not string text
            || !ValidateNumericValue((TextBox)sender, text, 59))
            e.CancelCommand();
    }
    #endregion

    #region TxbMinutes_OnPreviewKeyDown
    /// <summary>
    /// Increments or decrements the minutes when the up or down arrow keys are pressed.
    /// </summary>
    /// <param name="sender"></param>
    /// <param name="e"></param>
    private void TxbMinutes_OnPreviewKeyDown(object sender, KeyEventArgs e)
    {
        switch (e.Key)
        {
            case Key.Up:
                Value = Value.AddMinutes(1);
                e.Handled = true;
                break;

            case Key.Down:
                Value = Value.AddMinutes(-1);
                e.Handled = true;
                break;
        }
    }
    #endregion

    #region TxbMinutes_OnPreviewMouseWheel
    /// <summary>
    /// Increments or decrements the minutes when the mouse wheel is scrolled.
    /// </summary>
    /// <param name="sender"></param>
    /// <param name="e"></param>
    private void TxbMinutes_OnPreviewMouseWheel(object sender, MouseWheelEventArgs e)
    {
        if (e.Delta > 0)
            Value = Value.AddMinutes(1);
        else if (e.Delta < 0)
            Value = Value.AddMinutes(-1);
    }
    #endregion

    #region TxbMinutes_OnPreviewTextInput
    /// <summary>
    /// Allows only valid numeric input for the minutes TextBox.
    /// </summary>
    /// <param name="sender"></param>
    /// <param name="e"></param>
    private void TxbMinutes_OnPreviewTextInput(object sender, TextCompositionEventArgs e) =>
        e.Handled = !ValidateNumericValue((TextBox)sender, e.Text, 59);
    #endregion

    #region ValueChangedCallback
    /// <summary>
    /// Updates the TextBoxes when the Value property changes.
    /// </summary>
    /// <param name="d"></param>
    /// <param name="e"></param>
    private static void ValueChangedCallback(DependencyObject d, DependencyPropertyChangedEventArgs e) =>
        ((TimePicker)d).UpdateTextBoxes();
    #endregion

    #endregion

    #region Private Methods

    #region UpdateTextBoxes
    /// <summary>
    /// Updates the hours and minutes TextBoxes to reflect the current Value.
    /// </summary>
    private void UpdateTextBoxes()
    {
        string hoursText = ((int)Value.TotalHours).ToString("00");
        string minutesText = Value.Minutes.ToString("00");

        if (TxbHours.Text != hoursText)
            TxbHours.Text = hoursText;

        if (TxbMinutes.Text != minutesText)
            TxbMinutes.Text = minutesText;
    }
    #endregion

    #region ValidateNumericValue
    /// <summary>
    /// Validates that the new text input will result in a valid numeric value within the specified range.
    /// </summary>
    /// <param name="textBox"></param>
    /// <param name="newText"></param>
    /// <param name="max"></param>
    /// <returns></returns>
    private bool ValidateNumericValue(TextBox textBox, string newText, int max)
    {
        string futureText = textBox.Text
            .Remove(textBox.SelectionStart, textBox.SelectionLength)
            .Insert(textBox.SelectionStart, newText);

        return Int32.TryParse(futureText, out int value)
               && value >= 0
               && value <= max;
    }
    #endregion

    #endregion
}