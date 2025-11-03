using HelperClasses.Classes;

namespace WorkHours7.Models;

public class Settings : NotifyPropertyChanged
{
    #region Properties

    /// <summary>
    /// Gets or sets the starting date for calculating the balance.
    /// </summary>
    public DateTime BalanceStartDate
    {
        get => _balanceStartDate;
        set => SetField(ref _balanceStartDate, value);
    }

    /// <summary>
    /// Gets or sets a value indicating whether extra hours should be calculated.
    /// </summary>
    public bool ShouldCalculateExtraHours
    {
        get => _shouldCalculateExtraHours;
        set => SetField(ref _shouldCalculateExtraHours, value);
    }

    /// <summary>
    /// Gets or sets the user's target balance value.
    /// </summary>
    public TimeSpan TargetBalance
    {
        get => _targetBalance;
        set => SetField(ref _targetBalance, value);
    }

    /// <summary>
    /// Gets or sets the deadline by which the target balance must be achieved.
    /// </summary>
    public DateTime TargetBalanceDeadline
    {
        get => _targetBalanceDeadline;
        set => SetField(ref _targetBalanceDeadline, value);
    }

    #endregion

    private DateTime _balanceStartDate;
    private bool _shouldCalculateExtraHours;
    private TimeSpan _targetBalance;
    private DateTime _targetBalanceDeadline;
}