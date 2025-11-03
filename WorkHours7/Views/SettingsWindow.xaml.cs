using System.Windows;
using WorkHours7.Services;

namespace WorkHours7.Views;

/// <summary>
/// Interaction logic for SettingsWindow.xaml
/// </summary>
public partial class SettingsWindow : Window
{
    public SettingsWindow()
    {
        InitializeComponent();

        Rect workingArea = SystemParameters.WorkArea;
        Left = workingArea.Right - Width;
        Top = workingArea.Bottom - Height - WindowService.Instance.MainWindowHeight;
    }

    #region Events

    #region SettingsWindow_OnLoaded
    private void SettingsWindow_OnLoaded(object sender, RoutedEventArgs e) =>
        WindowService.Instance.RemoveCloseButton(this);
    #endregion

    #region BtnClose_OnClick
    /// <summary>
    /// Closes the window.
    /// </summary>
    /// <param name="sender"></param>
    /// <param name="e"></param>
    private void BtnClose_OnClick(object sender, RoutedEventArgs e) =>
        Close();
    #endregion

    #endregion
}