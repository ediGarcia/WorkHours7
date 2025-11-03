using System.Collections.ObjectModel;
using HelperClasses.Classes;
using HelperExtensions;
using HelperMethods;
using System.ComponentModel;
using System.Windows.Input;
using HelperClasses.Classes.Month;
using WorkHours7.Models;
using WorkHours7.Services;

namespace WorkHours7.ViewModels;

public class CalendarViewModel : NotifyPropertyChanged
{
    #region Properties

    /// <summary>
    /// Selects the next month. If the current month is December 9999, it wraps around to January 0001.
    /// </summary>
    public ICommand GoToNextMonth { get; }

    /// <summary>
    /// Selects the previous month. If the current month is January 0001, it wraps around to December 9999.
    /// </summary>
    public ICommand GoToPreviousMonth { get; }

    /// <summary>
    /// Selects the current month. Disabled if the current month is already selected.
    /// </summary>
    public ICommand GoToToday { get; }

    /// <summary>
    /// Gets the time entries for the selected month.
    /// </summary>
    public IReadOnlyList<TimeEntry> MonthEntries
    {
        get => _monthEntries;
        private set => SetField(ref _monthEntries, value);
    }

    /// <summary>
    /// Saves all modified time entries to the data source.
    /// </summary>
    public ICommand SaveChanges { get; }

    /// <summary>
    /// Gets or sets the currently selected month. Changing this property updates the <see cref="MonthEntries" /> accordingly.
    /// </summary>
    public MonthYear SelectedMonth
    {
        get => _selectedMonth;
        private set
        {
            _cachedSummary[_selectedMonth] = WeeklySummary.ToArray();
            SetField(ref _selectedMonth, value);
            UpdateMonthEntries();
        }
    }

    /// <summary>
    /// Sets the credited time of the specified <see cref="TimeEntry"/> to a full day (8 hours).
    /// </summary>
    public ICommand SetFullDayCreditedTime { get; }

    /// <summary>
    /// Sets the credited time of the specified <see cref="TimeEntry"/> to a part day (4 hours).
    /// </summary>
    public ICommand SetPartTimeCreditedTime { get; }

    /// <summary>
    /// Gets the weekly summary of worked time for the currently selected month.
    /// </summary>
    public ObservableCollection<TimeSpan> WeeklySummary { get; } = [];

    /// <summary>
    /// Sets the credited time of the specified <see cref="TimeEntry"/> to zero.
    /// </summary>
    public ICommand ZeroCreditedTime { get; }

    #endregion

    private readonly SortedDictionary<DateTime, TimeEntry> _cachedEntries = [];
    private readonly Dictionary<MonthYear, TimeSpan[]> _cachedSummary = [];
    private readonly Dictionary<DateTime, TimeEntry> _modifiedEntries = [];

    private IReadOnlyList<TimeEntry> _monthEntries;
    private MonthYear _selectedMonth;

    public CalendarViewModel()
    {
        GoToNextMonth = new RelayCommand(GoToNextMonth_OnExecuted);
        GoToPreviousMonth = new RelayCommand(GoToPreviousMonth_OnExecuted);
        GoToToday = new RelayCommand(GoToToday_OnExecuted, GoToToday_OnCanExecute);
        SaveChanges = new RelayCommand(SaveChanges_OnExecuted);
        SetFullDayCreditedTime = new RelayCommand<TimeEntry>(SetFullDayCreditedTime_OnExecuted);
        SetPartTimeCreditedTime = new RelayCommand<TimeEntry>(SetPartTimeCreditedTime_OnExecuted);
        ZeroCreditedTime = new RelayCommand<TimeEntry>(ZeroCreditedTime_OnExecuted);

        SelectedMonth = new();
    }

    #region Events

    #region GoToNextMonth_OnExecuted
    /// <summary>
    /// Selects the next month. If the current month is December 9999, it wraps around to January 0001.
    /// </summary>
    private void GoToNextMonth_OnExecuted() =>
        SelectedMonth =
            SelectedMonth.IsSameMonth(DateTime.MaxValue)
                ? MonthYear.FromDateTime(DateTime.MinValue)
                : SelectedMonth.AddMonths(1);
    #endregion

    #region GoToPreviousMonth_OnExecuted
    /// <summary>
    /// Selects the previous month. If the current month is January 0001, it wraps around to December 9999.
    /// </summary>
    private void GoToPreviousMonth_OnExecuted() =>
        SelectedMonth =
            SelectedMonth.IsSameMonth(DateTime.MinValue)
                ? MonthYear.FromDateTime(DateTime.MaxValue)
                : SelectedMonth.AddMonths(-1);
    #endregion

    #region GoToToday_OnCanExecute
    /// <summary>
    /// Verifies if the <see cref="GoToToday"/> command can be executed. It can be executed only if the selected month is not the current month.
    /// </summary>
    /// <returns></returns>
    private bool GoToToday_OnCanExecute() =>
        !SelectedMonth.IsSameMonth(DateTime.Today);
    #endregion

    #region GoToToday_OnExecuted
    /// <summary>
    /// Selects the current month.
    /// </summary>
    private void GoToToday_OnExecuted() =>
        SelectedMonth = MonthYear.FromDateTime(DateTime.Today);
    #endregion

    #region SaveChanges_OnExecuted
    /// <summary>
    /// Saves all modified time entries to the data source.
    /// </summary>
    private void SaveChanges_OnExecuted() =>
        DataService.SaveTimeEntries(_modifiedEntries.Values);
    #endregion

    #region SetFullDayCreditedTime_OnExecuted
    /// <summary>
    /// Sets the credited time of the specified <see cref="TimeEntry"/> to a full day (8 hours).
    /// </summary>
    /// <param name="timeEntry"></param>
    private void SetFullDayCreditedTime_OnExecuted(TimeEntry timeEntry) =>
        timeEntry.CreditedTime = Constants.FullDayTime;
    #endregion

    #region SetPartTimeCreditedTime_OnExecuted
    /// <summary>
    /// Sets the credited time of the specified <see cref="TimeEntry"/> to a part day (4 hours).
    /// </summary>
    /// <param name="timeEntry"></param>
    private void SetPartTimeCreditedTime_OnExecuted(TimeEntry timeEntry) =>
        timeEntry.CreditedTime = Constants.PartTime;
    #endregion

    #region TimEntry_PropertyChanged
    /// <summary>
    /// Signals that a property of a <see cref="TimeEntry"/> has changed. The modified entry is added to the list of modified entries.
    /// </summary>
    /// <param name="sender"></param>
    /// <param name="e"></param>
    private void TimEntry_PropertyChanged(object? sender, PropertyChangedEventArgs e)
    {
        TimeEntry entry = sender as TimeEntry;

        entry.IsTimerRunning = false;
        _modifiedEntries[entry.Date] = entry;

        UpdateWeeklySummary(entry.Date);
    }
    #endregion

    #region ZeroCreditedTime_OnExecuted
    /// <summary>
    /// Sets the credited time of the specified <see cref="TimeEntry"/> to zero.
    /// </summary>
    /// <param name="timeEntry"></param>
    private void ZeroCreditedTime_OnExecuted(TimeEntry timeEntry) =>
        timeEntry.CreditedTime = TimeSpan.Zero;
    #endregion

    #endregion

    #region Private Methods

    #region SwitchWeeklySummary
    /// <summary>
    /// Switches the weekly summary to reflect the currently selected month.
    /// </summary>
    private void SwitchWeeklySummary()
    {
        WeeklySummary.Clear();

        if (_cachedSummary.TryGetValue(SelectedMonth, out TimeSpan[] summary))
            WeeklySummary.AddRange(summary);
        else
        {
            for (int i = 0; i < MonthEntries.Count; i += 7)
            {
                TimeSpan weeklyTotal = TimeSpan.Zero;

                if (MonthEntries[i].Date < DateTime.Today)
                    for (int j = 0; j < 7; j++)
                    {
                        TimeEntry entry = MonthEntries[i + j];

                        if (entry.Date == DateTime.Today)
                            break;

                        weeklyTotal += entry.WorkedTime;
                    }

                WeeklySummary.Add(weeklyTotal);
            }

            _cachedSummary[SelectedMonth] = WeeklySummary.ToArray();
        }
    }
    #endregion

    #region UpdateMonthEntries
    /// <summary>
    /// Updates the month entries according to <see cref="SelectedMonth"/>. Fetches the data source if necessary.
    /// </summary>
    private void UpdateMonthEntries()
    {
        DateTime firstDay = DateTimeMethods.GetFirstDayOfWeek(SelectedMonth.ToDateTime());
        DateTime lastDay = DateTimeMethods.GetLastDayOfWeek(DateTimeMethods.GetLastDayOfMonth(SelectedMonth));
        IEnumerable<TimeEntry> newEntries = null;

        if (_cachedEntries.IsEmpty())
            newEntries = DataService.GetTimeEntries(firstDay, lastDay);
        else
        {
            DateTime firstExistingDate = _cachedEntries.First().Key;
            DateTime lastExistingDate = _cachedEntries.Last().Key;

            if (firstDay < firstExistingDate)
                newEntries = DataService.GetTimeEntries(firstDay, DateTimeMethods.Min(lastDay, firstExistingDate));
            else if (lastDay > lastExistingDate)
                newEntries = DataService.GetTimeEntries(DateTimeMethods.Max(firstDay, lastExistingDate), lastDay);
        }

        if (newEntries != null)
            foreach (TimeEntry timeEntry in newEntries)
            {
                timeEntry.PropertyChanged += TimEntry_PropertyChanged;
                _cachedEntries[timeEntry.Date] = timeEntry;
            }

        MonthEntries = _cachedEntries.SkipWhile(_ => _.Key < firstDay).TakeWhile(_ => _.Key <= lastDay).ToArray(_ => _.Value);
        SwitchWeeklySummary();
        
    }
    #endregion

    #region UpdateWeeklySummary
    /// <summary>
    /// Updates the summarized time for the week containing the specified base date.
    /// </summary>
    /// <param name="baseDate"></param>
    private void UpdateWeeklySummary(DateTime baseDate)
    {
        DateTime firstDate = DateTimeMethods.GetFirstDayOfWeek(baseDate);
        TimeSpan newSummarizedTime = TimeSpan.Zero;

        for (int i = 0; i < 7; i++)
            newSummarizedTime += _cachedEntries[firstDate.AddDays(i)].WorkedTime;

        int weekIndex = (firstDate - DateTimeMethods.GetFirstDayOfWeek(SelectedMonth.ToDateTime())).Days / 7;
        WeeklySummary[weekIndex] = newSummarizedTime;
    }
    #endregion

    #endregion
}