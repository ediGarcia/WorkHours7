using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Interop;
using HelperExtensions;

namespace WorkHours7.Services;

public class WindowService
{
    #region Properties

    /// <summary>
    /// Gets the singleton instance of the <see cref="WindowService"/>.
    /// </summary>
    public static WindowService Instance { get; } = new();

    /// <summary>
    /// Gets a value indicating whether any dialog is currently open.
    /// </summary>
    public bool IsDialogOpen => _openedDialogs.Count > 0;

    /// <summary>
    /// Gets the height of the main window.
    /// </summary>
    public double MainWindowHeight { get; } = 115;

    /// <summary>
    /// Gets or sets a value indicating whether the application windows should stay on top.
    /// </summary>
    public bool StayOnTop { get; set; } = true;

    #endregion

    // ReSharper disable InconsistentNaming
    private const int GWL_STYLE = -16;
    // ReSharper disable once IdentifierTypo
    private const int WS_SYSMENU = 0x80000;
    // ReSharper restore InconsistentNaming

    [DllImport("user32.dll", SetLastError = true)]
    private static extern int GetWindowLong(IntPtr hWnd, int nIndex);

    [DllImport("user32.dll")]
    private static extern int SetWindowLong(IntPtr hWnd, int nIndex, int dwNewLong);

    private readonly Dictionary<Type, Window> _openedDialogs = [];

    #region Events

    #region Window_Closed
    /// <summary>
    /// Clears the window information after closing it.
    /// </summary>
    /// <param name="sender"></param>
    /// <param name="e"></param>
    private void Window_Closed(object? sender, EventArgs e)
    {
        Window window = (Window)sender;
        window.Closed -= Window_Closed;

        _openedDialogs.Remove(window.GetType());

        if (window.Tag is Action callback)
            callback();

        window.Tag = null;
    }
    #endregion

    #endregion

    #region Public Methods

    #region CloseAllDialogs
    /// <summary>
    /// Closes all opened dialogs.
    /// </summary>
    public void CloseAllDialogs() =>
        _openedDialogs.ForEach(_ => _.Value.Close());
    #endregion

    #region RemoveCloseButton
    /// <summary>
    /// Removes the close button from the specified window.
    /// </summary>
    /// <param name="window"></param>
    public void RemoveCloseButton(Window window)
    {
        nint hwnd = new WindowInteropHelper(window).Handle;
        SetWindowLong(hwnd, GWL_STYLE, GetWindowLong(hwnd, GWL_STYLE) & ~WS_SYSMENU);
    }
    #endregion

    #region ShowDialog
    /// <summary>
    /// Shows a dialog of the specified type. Create one if needed.
    /// </summary>
    /// <param name="callback">Callback function to be called whenever the dialog is closed.</param>
    /// <typeparam name="T"></typeparam>
    public void ShowDialog<T>(Action callback) where T : Window, new()
    {
        Type windowType = typeof(T);

        if (!_openedDialogs.TryGetValue(windowType, out Window window))
        {
            window = new T { Tag = callback };
            window.Closed += Window_Closed;
            _openedDialogs[windowType] = window;
        }

        window.Show();
        window.Activate();
    }
    #endregion

    #endregion
}