using HelperClasses.Classes.Month;
using HelperExtensions;
using HelperMethods;
using System.Globalization;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace WorkHours7.Controls;

/// <summary>
/// Interaction logic for DatePicker.xaml
/// </summary>
public partial class DatePicker : UserControl
{
    #region Properties

    /// <summary>
    /// Gets or sets the brush used for accent elements in the control.
    /// </summary>
    public Brush AccentBrush
    {
        get => (Brush)GetValue(AccentBrushProperty);
        set => SetValue(AccentBrushProperty, value);
    }

    /// <summary>
    /// Gets or sets the brush used for the border of the control.
    /// </summary>
    public new Brush BorderBrush
    {
        get => (Brush)GetValue(BorderBrushProperty);
        set => SetValue(BorderBrushProperty, value);
    }

    /// <summary>
    /// Gets or sets the thickness of the border around the control.
    /// </summary>
    public new Thickness BorderThickness
    {
        get => (Thickness)GetValue(BorderThicknessProperty);
        set => SetValue(BorderThicknessProperty, value);
    }

    /// <summary>
    /// Gets or sets the corner radius of the control's border.
    /// </summary>
    public CornerRadius CornerRadius
    {
        get => (CornerRadius)GetValue(CornerRadiusProperty);
        set => SetValue(CornerRadiusProperty, value);
    }

    /// <summary>
    /// Gets or sets the date format string used for displaying the selected date.
    /// </summary>
    public string DateFormat
    {
        get => (string)GetValue(DateFormatProperty);
        set => SetValue(DateFormatProperty, value);
    }

    /// <summary>
    /// Gets the collection of date formats used for converting user input into a DateTime object.
    /// </summary>
    public IReadOnlyCollection<string> ConversionDateFormats { get; } =
    [
        "d/M/yy",
        "d/M/yyyy",

        "d/MM/yy",
        "d/MM/yyyy",

        "d/MMM/yy",
        "d/MMM/yyyy",

        "d/MMMM/yy",
        "d/MMMM/yyyy",

        "dd/M/yy",
        "dd/M/yyyy",

        "dd/MM/yy",
        "dd/MM/yyyy",

        "dd/MMM/yy",
        "dd/MMM/yyyy",

        "dd/MMMM/yy",
        "dd/MMMM/yyyy",

        "yyyy-M-d",
        "yyyy-M-dd",

        "yyyy-MM-d",
        "yyyy-MM-dd",

        "M/d/yy",
        "M/d/yyyy",

        "M/dd/yy",
        "M/dd/yyyy",

        "MM/d/yy",
        "MM/d/yyyy",

        "MM/dd/yy",
        "MM/dd/yyyy",
    ];

    /// <summary>
    /// Gets or sets the maximum selectable date.
    /// </summary>
    public DateTime Maximum
    {
        get => (DateTime)GetValue(MaximumProperty);
        set => SetValue(MaximumProperty, value);
    }

    /// <summary>
    /// Gets or sets the minimum selectable date.
    /// </summary>
    public DateTime Minimum
    {
        get => (DateTime)GetValue(MinimumProperty);
        set => SetValue(MinimumProperty, value);
    }

    /// <summary>
    /// Gets or sets the currently selected date.
    /// </summary>
    public DateTime SelectedDate
    {
        get => (DateTime)GetValue(SelectedDateProperty);
        set => SetValue(SelectedDateProperty, value);
    }

    /// <summary>
    /// Gets or sets the currently selected month and year.
    /// </summary>
    public MonthYear SelectedMonth
    {
        get => (MonthYear)GetValue(SelectedMonthProperty);
        set => SetValue(SelectedMonthProperty, value);
    }

    public static readonly DependencyProperty AccentBrushProperty =
        DependencyProperty.Register(
            nameof(AccentBrush),
            typeof(Brush),
            typeof(DatePicker),
            new FrameworkPropertyMetadata(
                Brushes.DodgerBlue,
                FrameworkPropertyMetadataOptions.AffectsRender));

    public new static readonly DependencyProperty BorderBrushProperty =
        DependencyProperty.Register(
            nameof(BorderBrush),
            typeof(Brush),
            typeof(DatePicker),
            new FrameworkPropertyMetadata(
                Brushes.DarkGray,
                FrameworkPropertyMetadataOptions.AffectsRender));

    public new static readonly DependencyProperty BorderThicknessProperty =
        DependencyProperty.Register(
            nameof(BorderThickness),
            typeof(Thickness),
            typeof(DatePicker),
            new FrameworkPropertyMetadata(
                new Thickness(1),
                FrameworkPropertyMetadataOptions.AffectsRender));

    public static readonly DependencyProperty CornerRadiusProperty =
        DependencyProperty.Register(
            nameof(CornerRadius),
            typeof(CornerRadius),
            typeof(DatePicker),
            new FrameworkPropertyMetadata(
                new CornerRadius(5),
                FrameworkPropertyMetadataOptions.AffectsRender));

    public static readonly DependencyProperty DateFormatProperty =
        DependencyProperty.Register(
            nameof(DateFormat),
            typeof(string),
            typeof(DatePicker),
            new FrameworkPropertyMetadata(
                "dd/MM/yyyy",
                FrameworkPropertyMetadataOptions.AffectsRender | FrameworkPropertyMetadataOptions.BindsTwoWayByDefault,
                SelectedDateChangedCallback));

    public static readonly DependencyProperty MaximumProperty =
        DependencyProperty.Register(
            nameof(Maximum),
            typeof(DateTime),
            typeof(DatePicker),
            new FrameworkPropertyMetadata(
                DateTime.MaxValue,
                FrameworkPropertyMetadataOptions.AffectsRender | FrameworkPropertyMetadataOptions.BindsTwoWayByDefault,
                BoundsChangedCallback));

    public static readonly DependencyProperty MinimumProperty =
        DependencyProperty.Register(
            nameof(Minimum),
            typeof(DateTime),
            typeof(DatePicker),
            new FrameworkPropertyMetadata(
                DateTime.MinValue,
                FrameworkPropertyMetadataOptions.AffectsRender | FrameworkPropertyMetadataOptions.BindsTwoWayByDefault,
                BoundsChangedCallback));

    public static readonly DependencyProperty SelectedDateProperty =
        DependencyProperty.Register(
            nameof(SelectedDate),
            typeof(DateTime),
            typeof(DatePicker),
            new FrameworkPropertyMetadata(
                DateTime.Today,
                FrameworkPropertyMetadataOptions.AffectsRender | FrameworkPropertyMetadataOptions.BindsTwoWayByDefault,
                SelectedDateChangedCallback,
                CoerceSelectedDateCallback));

    public static readonly DependencyProperty SelectedMonthProperty =
        DependencyProperty.Register(
            nameof(SelectedMonth),
            typeof(MonthYear),
            typeof(DatePicker),
            new FrameworkPropertyMetadata(
                new MonthYear(),
                FrameworkPropertyMetadataOptions.AffectsRender | FrameworkPropertyMetadataOptions.BindsTwoWayByDefault,
                SelectedMonthChangedCallback,
                CoerceSelectedMonthCallback));

    #endregion

    public DatePicker()
    {
        InitializeComponent();
        UpdateTextBox();
        UpdateCalendar();
    }

    #region Events

    #region BtnDate_OnClick
    /// <summary>
    /// Sets the selected date to the date represented by the clicked button and closes the calendar.
    /// </summary>
    /// <param name="sender"></param>
    /// <param name="e"></param>
    private void BtnDate_OnClick(object sender, RoutedEventArgs e)
    {
        SelectedDate = (DateTime)(sender as Button).Tag;
        TgbCalendar.IsChecked = false;
    }
    #endregion

    #region CoerceSelectedDateCallback
    /// <summary>
    /// Coerces the selected date to be within the defined minimum and maximum bounds.
    /// </summary>
    /// <param name="d"></param>
    /// <param name="baseValue"></param>
    /// <returns></returns>
    private static object CoerceSelectedDateCallback(DependencyObject d, object baseValue)
    {
        DatePicker datePicker = d as DatePicker;
        return GenericMethods.Coerce((DateTime)baseValue, datePicker.Minimum, datePicker.Maximum).Date;
    }
    #endregion

    #region CoerceSelectedMonthCallback
    /// <summary>
    /// Coerces the selected month to be within the defined minimum and maximum bounds.
    /// </summary>
    /// <param name="d"></param>
    /// <param name="baseValue"></param>
    /// <returns></returns>
    private static object CoerceSelectedMonthCallback(DependencyObject d, object baseValue)
    {
        DatePicker datePicker = d as DatePicker;
        return GenericMethods.Coerce((MonthYear)baseValue, datePicker.Minimum.GetMonth(), datePicker.Maximum.GetMonth());
    }
    #endregion

    #region BoundsChangedCallback
    /// <summary>
    /// Coerces the selected date and month when the minimum or maximum bounds change.
    /// </summary>
    /// <param name="d"></param>
    /// <param name="e"></param>
    private static void BoundsChangedCallback(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        DatePicker datePicker = (DatePicker)d;
        datePicker.CoerceValue(SelectedDateProperty);
        datePicker.CoerceValue(SelectedMonthProperty);
    }
    #endregion

    #region RdbNextMonth_OnClick
    /// <summary>
    /// Updates the selected month to the next month when the next month button is clicked.
    /// </summary>
    /// <param name="sender"></param>
    /// <param name="e"></param>
    private void RdbNextMonth_OnClick(object sender, RoutedEventArgs e) =>
        SelectedMonth = SelectedMonth.AddMonths(1);
    #endregion

    #region RdbPreviousMonth_OnClick
    /// <summary>
    /// Updates the selected month to the previous month when the previous month button is clicked.
    /// </summary>
    /// <param name="sender"></param>
    /// <param name="e"></param>
    private void RdbPreviousMonth_OnClick(object sender, RoutedEventArgs e) =>
        SelectedMonth = SelectedMonth.AddMonths(-1);
    #endregion

    #region SelectedDateChangedCallback
    /// <summary>
    /// Updates the text box when the selected date changes.
    /// </summary>
    /// <param name="d"></param>
    /// <param name="e"></param>
    private static void SelectedDateChangedCallback(DependencyObject d, DependencyPropertyChangedEventArgs e) =>
        (d as DatePicker).UpdateTextBox();
    #endregion

    #region SelectedMonthChangedCallback
    /// <summary>
    /// Updates the calendar display when the selected month changes.
    /// </summary>
    /// <param name="d"></param>
    /// <param name="e"></param>
    private static void SelectedMonthChangedCallback(DependencyObject d, DependencyPropertyChangedEventArgs e) =>
        (d as DatePicker).UpdateCalendar();
    #endregion

    #region TgbCalendar_OnChecked
    /// <summary>
    /// Updates the selected month to match the month of the selected date when the calendar toggle button is checked.
    /// </summary>
    /// <param name="sender"></param>
    /// <param name="e"></param>
    private void TgbCalendar_OnChecked(object sender, RoutedEventArgs e) =>
        SelectedMonth = SelectedDate.GetMonth();
    #endregion

    #region TxbDate_OnLostFocus
    /// <summary>
    /// Updates the selected date based on the text box input when it loses focus.
    /// </summary>
    /// <param name="sender"></param>
    /// <param name="e"></param>
    private void TxbDate_OnLostFocus(object sender, RoutedEventArgs e)
    {
        List<string> validFormats = [DateFormat, .. ConversionDateFormats];

        foreach (string dateFormat in validFormats)
            if (DateTime.TryParseExact(TxbDate.Text, dateFormat, CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime newDate))
            {
                if (newDate != SelectedDate)
                    SelectedDate = newDate;

                return;
            }

        UpdateTextBox();
    }
    #endregion

    #endregion

    #region Private Methods

    #region UpdateCalendar
    /// <summary>
    /// Updates the calendar display to show the days of the selected month.
    /// </summary>
    private void UpdateCalendar()
    {
        DateTime currentDay = DateTimeMethods.GetFirstDayOfWeek(SelectedMonth.ToDateTime());
        DateTime lastDay = DateTimeMethods.GetLastDayOfWeek(DateTimeMethods.GetLastDayOfMonth(SelectedMonth));

        ItcCalendar.Items.Clear();
        for (; currentDay <= lastDay; currentDay = currentDay.AddDays(1))
            ItcCalendar.Items.Add(currentDay);

        TxbMonth.Text = SelectedMonth.ToString("MMMM yyyy");
        RdbNextMonth.Visibility = SelectedMonth.AddMonths(1) > Maximum
            ? Visibility.Hidden
            : Visibility.Visible;
        RdbPreviousMonth.Visibility = SelectedMonth.AddMonths(-1) < Minimum
            ? Visibility.Hidden
            : Visibility.Visible;
    }
    #endregion

    #region UpdateTextBox
    /// <summary>
    /// Updates the text box to display the currently selected date in the specified format.
    /// </summary>
    private void UpdateTextBox()
    {
        string newText = SelectedDate.ToString(DateFormat);

        if (newText != TxbDate.Text)
            TxbDate.Text = newText;
    }
    #endregion

    #endregion
}