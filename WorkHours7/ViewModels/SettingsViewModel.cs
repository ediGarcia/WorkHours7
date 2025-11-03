using System.Windows.Input;
using HelperClasses.Classes;
using WorkHours7.Models;
using WorkHours7.Services;

namespace WorkHours7.ViewModels;

public class SettingsViewModel : NotifyPropertyChanged
{
    #region Properties

    /// <summary>
    /// Saves the current settings to the database.
    /// </summary>
    public ICommand SaveSettings { get; }

    /// <summary>
    /// Gets or sets the application settings.
    /// </summary>
    public Settings Settings
    {
        get => _settings;
        set => SetField(ref _settings, value);
    }

    #endregion

    private Settings _settings;

    public SettingsViewModel()
    {
        Settings = DataService.GetSettings();
        SaveSettings = new RelayCommand(SaveSettings_OnExecuted);
    }

    #region Events

    #region SaveSettings_OnExecuted
    /// <summary>
    /// Saves the current settings to the database.
    /// </summary>
    private void SaveSettings_OnExecuted() =>
        DataService.SaveSettings();
    #endregion

    #endregion
}