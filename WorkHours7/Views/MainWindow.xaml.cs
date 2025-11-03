using System.Windows;
using WorkHours7.Services;

namespace WorkHours7.Views;

/// <summary>
/// Interaction logic for MainWindow.xaml
/// </summary>
// ReSharper disable once UnusedMember.Global
public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();

        Rect workingArea = SystemParameters.WorkArea;
        Left = workingArea.Right - Width;
        Top = workingArea.Bottom - Height;
    }

    #region Events

    #region MainWindow_OnClosed
    /// <summary>
    /// Closes all dialog windows.
    /// </summary>
    /// <param name="sender"></param>
    /// <param name="e"></param>
    private void MainWindow_OnClosed(object? sender, EventArgs e) =>
        WindowService.Instance.CloseAllDialogs();
    #endregion

    #region MainWindow_OnLoaded
    /// <summary>
    /// Removes the close button from the window.
    /// </summary>
    /// <param name="sender"></param>
    /// <param name="e"></param>
    private void MainWindow_OnLoaded(object sender, RoutedEventArgs e) =>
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