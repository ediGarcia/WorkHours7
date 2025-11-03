using HelperClasses.Classes;
using SqlCommands.Attributes;

namespace WorkHours7.Models;

[SqlTable(orderBy: "Date")]
public class TimeEntry : NotifyPropertyChanged
{
    #region Properties

    /// <summary>
    /// Gets or sets the credited work time for the time entry.
    /// </summary>
    public TimeSpan CreditedTime
    {
        get => _creditedTime;
        set => SetField(ref _creditedTime, value);
    }

    /// <summary>
    /// Gets or sets the date of the current time entry.
    /// </summary>
    [SqlColumn(isPrimaryKey: true)]
    public DateTime Date
    {
        get => _date;
        set => SetField(ref _date, value);
    }

    /// <summary>
    /// Gets or sets a value indicating whether the timer is currently running for the time entry.
    /// </summary>
    public bool IsTimerRunning
    {
        get => _isTimerRunning;
        set => SetField(ref _isTimerRunning, value);
    }

    /// <summary>
    /// Gets or sets the last started time for the time entry.
    /// </summary>
    public DateTime LastUpdateTime
    {
        get => _lastUpdateTime;
        set => SetField(ref _lastUpdateTime, value);
    }

    /// <summary>
    /// Gets or sets the worked time for the time entry.
    /// </summary>
    public TimeSpan WorkedTime
    {
        get => _workedTime;
        set => SetField(ref _workedTime, value);
    }

    #endregion

    private TimeSpan _creditedTime;
    private DateTime _date;
    private bool _isTimerRunning;
    private DateTime _lastUpdateTime;
    private TimeSpan _workedTime;
}