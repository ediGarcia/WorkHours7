using HelperClasses.Classes;
using HelperMethods;
using System.Diagnostics;
using System.Windows.Input;
using System.Windows.Threading;
using WorkHours7.Models;
using WorkHours7.Services;
using WorkHours7.Views;

namespace WorkHours7.ViewModels;

public class MainViewModel : NotifyPropertyChanged
{
    #region Enums

    private enum StopWatchAction
    {
        Start,
        Stop,
        Restart,
        Reset
    }

    #endregion

    #region Properties

    /// <summary>
    /// Gets the current balance of worked time against expected work time for the selected period.
    /// </summary>
    public TimeSpan Balance
    {
        get => _balance;
        private set => SetField(ref _balance, value);
    }

    /// <summary>
    /// Closes the "Start/Stop At..." popup.
    /// </summary>
    public ICommand CloseTimePopup { get; }

    /// <summary>
    /// Gets the current system time.
    /// </summary>
    public TimeSpan CurrentTime => DateTime.Now.TimeOfDay;

    /// <summary>
    /// Gets the estimated exit time based on current progress and credited time.
    /// </summary>
    public DateTime ExitTime => DateTimeMethods.RoundToMinutes(DateTime.Now + ExpectedWorkTime - WorkedTime);

    /// <summary>
    /// Gets the expected time to reach the required work hours for the day.
    /// </summary>
    public TimeSpan ExpectedWorkTime => Constants.FullDayTime - _timeData.CreditedTime + ExtraHours;

    /// <summary>
    /// Gets the needed extra hours to reach the expected work time.
    /// </summary>
    public TimeSpan ExtraHours
    {
        get => _extraHours;
        private set => SetField(ref _extraHours, value);
    }

    /// <summary>
    /// Gets whether a dialog is currently open.
    /// </summary>
    public bool IsDialogOpen => WindowService.Instance.IsDialogOpen;

    /// <summary>
    /// Gets or sets whether the "Start/Stop At..." popup is open.
    /// </summary>
    public bool IsTimePopupOpen
    {
        get => _isTimePopupOpen;
        set => SetField(ref _isTimePopupOpen, value);
    }

    /// <summary>
    /// Gets or sets whether the timer is currently running.
    /// </summary>
    public bool IsTimerRunning => _stopwatch.IsRunning;

    /// <summary>
    /// Gets the last time the timer was started or paused.
    /// </summary>
    public TimeSpan LastUpdateTime => _timeData.LastUpdateTime.TimeOfDay;

    /// <summary>
    /// Command to open the calendar dialog.
    /// </summary>
    public ICommand OpenCalendarDialog { get; }

    /// <summary>
    /// Command to open the settings dialog.
    /// </summary>
    public ICommand OpenSettingsDialog { get; }

    /// <summary>
    /// Opens the "Start/Stop At..." popup.
    /// </summary>
    public ICommand OpenTimePopup { get; }

    /// <summary>
    /// Command to reset the timer and clear time data.
    /// </summary>
    public ICommand ResetTimer { get; }

    /// <summary>
    /// Gets whether extra hours should be displayed based on user settings.
    /// </summary>
    public bool ShowExtraHours => _settings.ShouldCalculateExtraHours;

    /// <summary>
    /// Command to toggle the timer on or off.
    /// </summary>
    public ICommand ToggleTimer { get; }

    /// <summary>
    /// Gets the total time worked.
    /// </summary>
    public TimeSpan WorkedTime => _timeData.WorkedTime + _stopwatch.Elapsed;

    #endregion

    private TimeSpan _balance;
    private TimeSpan _extraHours;
    private bool _isTimePopupOpen;
    private readonly Settings _settings = DataService.GetSettings();
    private readonly Stopwatch _stopwatch = new();
    private TimeEntry _timeData;
    private readonly DispatcherTimer _timer = new() { Interval = TimeSpan.FromSeconds(1), IsEnabled = true };

    public MainViewModel()
    {
        LoadTimeData();

        CloseTimePopup = new RelayCommand(() => IsTimePopupOpen = false, () => IsTimePopupOpen);
        OpenCalendarDialog = new RelayCommand(OpenCalendarDialog_OnExecuted);
        OpenSettingsDialog = new RelayCommand(OpenSettingsDialog_OnExecuted);
        OpenTimePopup = new RelayCommand(OpenTimePopup_OnExecuted, () => !IsTimePopupOpen);
        ResetTimer = new RelayCommand(ResetTimer_OnExecuted, ResetTimer_OnCanExecute);
        ToggleTimer = new RelayCommand<DateTime?>(ToggleTimer_OnExecuted);

        _timer.Tick += Timer_OnTick;

        if (_timeData.IsTimerRunning)
        {
            _timeData.WorkedTime += DateTime.Now - _timeData.LastUpdateTime;
            ExecuteStopwatchAction(StopWatchAction.Start);
            NotifyChanges();
        }
    }

    #region Events

    #region Dialog_OnClosed
    /// <summary>
    /// Updates the window information after closing a dialog.
    /// </summary>
    private void Dialog_OnClosed()
    {
        if (!IsDialogOpen)
        {
            UpdateBalance();
            Notify(nameof(ShowExtraHours));
        }

        Notify(nameof(IsDialogOpen));
    }
    #endregion

    #region OpenCalendarDialog_OnExecuted
    /// <summary>
    /// Opens the calendar dialog.
    /// </summary>
    private void OpenCalendarDialog_OnExecuted()
    {
        WindowService.Instance.ShowDialog<CalendarWindow>(Dialog_OnClosed);
        Notify(nameof(IsDialogOpen));
    }
    #endregion

    #region OpenSettingsDialog_OnExecuted
    /// <summary>
    /// Opens the settings dialog.
    /// </summary>
    private void OpenSettingsDialog_OnExecuted()
    {
        WindowService.Instance.ShowDialog<SettingsWindow>(Dialog_OnClosed);
        Notify(nameof(IsDialogOpen));
    }
    #endregion

    #region OpenTimePopup_OnExecuted
    /// <summary>
    /// Opens the "Start/Stop At..." popup.
    /// </summary>
    private void OpenTimePopup_OnExecuted()
    {
        Notify(nameof(CurrentTime));
        IsTimePopupOpen = true;
    }
    #endregion

    #region ResetTimer_OnCanExecute
    /// <summary>
    /// Determines whether the reset timer command can execute.
    /// </summary>
    private bool ResetTimer_OnCanExecute() =>
        IsTimerRunning || WorkedTime > TimeSpan.Zero || _timeData.LastUpdateTime != DateTime.Today;
    #endregion

    #region ResetTimer_OnExecuted
    /// <summary>
    /// Resets the timer and clears all time tracking data.
    /// </summary>
    private void ResetTimer_OnExecuted()
    {
        ExecuteStopwatchAction(StopWatchAction.Reset);
        UpdateTimeData(TimeSpan.Zero, DateTime.Today, false);
        NotifyChanges();
    }
    #endregion

    #region Timer_OnTick
    /// <summary>
    /// Handles the timer tick event to update UI and reload data if the day has changed.
    /// </summary>
    private void Timer_OnTick(object? sender, EventArgs e)
    {
        if (DateTime.Today == _timeData.Date)
            NotifyChanges();
        else
        {
            UpdateTimeData(WorkedTime, _timeData.Date.Date.AddDays(1).AddTicks(-1), false);
            ExecuteStopwatchAction(StopWatchAction.Reset);
            LoadTimeData();

            if (IsTimerRunning)
            {
                ExecuteStopwatchAction(StopWatchAction.Start);
                UpdateTimeData(TimeSpan.Zero, DateTime.Today, true);
            }
        }
    }
    #endregion

    #region ToggleTimer_OnExecuted
    /// <summary>
    /// Toggles the timer state and adjusts time based on the provided parameter.
    /// </summary>
    private void ToggleTimer_OnExecuted(DateTime? parameter)
    {
        DateTime updateTime = DateTimeMethods.RemoveMilliseconds(DateTime.Now);
        TimeSpan timeDifference = TimeSpan.Zero;

        if (parameter.HasValue)
        {
            timeDifference = updateTime - parameter.Value;
            updateTime = parameter.Value;
        }

        if (IsTimerRunning)
        {
            UpdateTimeData(WorkedTime - timeDifference, updateTime, false);
            ExecuteStopwatchAction(StopWatchAction.Reset);
        }
        else
        {
            UpdateTimeData(WorkedTime, updateTime, true);
            _timeData.WorkedTime += DateTime.Now - updateTime;
            ExecuteStopwatchAction(StopWatchAction.Restart);
        }

        IsTimePopupOpen = false;
    }
    #endregion

    #endregion

    #region Private Methods

    #region LoadTimeData
    /// <summary>
    /// Loads time data for the current day and calculates expected work time.
    /// </summary>
    private void LoadTimeData()
    {
        _timeData = DataService.GetTimeEntry(DateTime.Today);
        UpdateBalance();
    }
    #endregion

    #region NotifyChanges
    /// <summary>
    /// Notifies the UI of changes in relevant properties.
    /// </summary>
    private void NotifyChanges()
    {
        Notify(nameof(ExitTime));
        Notify(nameof(ExpectedWorkTime));
        Notify(nameof(WorkedTime));
    }
    #endregion

    #region UpdateBalance
    /// <summary>
    /// Recalculates the balance and extra hours based on settings and time entries.
    /// </summary>
    private void UpdateBalance()
    {
        Balance = TimeSpan.Zero;
        ExtraHours = TimeSpan.Zero;

        if (DateTime.Today >= _settings.BalanceStartDate && DateTime.Today < _settings.TargetBalanceDeadline)
        {
            TimeSpan newBalance = TimeSpan.Zero;
            int validDaysCount = 0;

            foreach (TimeEntry timeEntry in DataService.GetTimeEntries(_settings.BalanceStartDate, _settings.TargetBalanceDeadline.AddDays(-1)))
                if (timeEntry.Date < DateTime.Today)
                    newBalance += timeEntry.WorkedTime - Constants.FullDayTime + timeEntry.CreditedTime;
                else if (timeEntry.CreditedTime < Constants.FullDayTime)
                    validDaysCount++;

            Balance = DateTimeMethods.RoundToMinutes(newBalance);

            if (_settings.ShouldCalculateExtraHours && _timeData.CreditedTime < Constants.FullDayTime && validDaysCount != 0)
                ExtraHours = DateTimeMethods.RoundToMinutes((_settings.TargetBalance - Balance) / validDaysCount);
        }

        NotifyChanges();
    }
    #endregion

    #region ExecuteStopwatchAction
    /// <summary>
    /// Executes the specified action on the stopwatch and updates the timer running state.
    /// </summary>
    /// <param name="action"></param>
    private void ExecuteStopwatchAction(StopWatchAction action)
    {
        switch (action)
        {
            case StopWatchAction.Start:
                _stopwatch.Start();
                break;

            case StopWatchAction.Stop:
                _stopwatch.Stop();
                break;

            case StopWatchAction.Restart:
                _stopwatch.Restart();
                break;

            case StopWatchAction.Reset:
                _stopwatch.Reset();
                break;
        }

        Notify(nameof(IsTimerRunning));
    }
    #endregion

    #region UpdateTimeData
    /// <summary>
    /// Updates the time entry with new worked time and last started time.
    /// </summary>
    private void UpdateTimeData(TimeSpan workedTime, DateTime lastUpdateTime, bool isTimerRunning)
    {
        _timeData.WorkedTime = workedTime;
        _timeData.LastUpdateTime = lastUpdateTime;
        _timeData.IsTimerRunning = isTimerRunning;

        Notify(nameof(LastUpdateTime));
        DataService.SaveTimeEntry(_timeData);
    }
    #endregion

    #endregion
}