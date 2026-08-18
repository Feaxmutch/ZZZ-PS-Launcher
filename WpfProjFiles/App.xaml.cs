using Microsoft.Win32;
using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Interop;

namespace ZZZ_PS_Launcher
{
    /// <summary>
    /// Interaction logic for App.xaml
    /// </summary>
    public partial class App : Application
    {
        [DllImport("dwmapi.dll", CharSet = CharSet.Unicode, SetLastError = true)]
        private static extern int DwmSetWindowAttribute(IntPtr hwnd, int attr, ref int attrValue, int attrSize);

        // Константа атрибута для тёмной темы (Windows 10 Build 19041+ и Windows 11)
        private const int DWMWA_USE_IMMERSIVE_DARK_MODE = 20;

        public event Action? OnUpdateBackground;

        public void RequestUpdateBackground()
        {
            OnUpdateBackground?.Invoke();
        }

        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);
            EventManager.RegisterClassHandler(
                typeof(Window),
                FrameworkElement.LoadedEvent,
                new RoutedEventHandler(OnWindowLoaded));

            MainWindow view = new();
            MainWindowVM viewModel = new();
            viewModel.SetView(view);
            view.DataContext = viewModel;
            view.Show();
        }

        private static void OnWindowLoaded(object sender, RoutedEventArgs e)
        {
            if (sender is Window window)
            {
                EnableDarkTitleBar(window);
            }
        }

        private static void EnableDarkTitleBar(Window window)
        {
            // Получаем дескриптор (HWND) окна WPF
            IntPtr hwnd = new WindowInteropHelper(window).Handle;

            if (hwnd != IntPtr.Zero)
            {
                int useDarkMode = 1; // 1 = Включить тёмную тему, 0 = Выключить
                DwmSetWindowAttribute(hwnd, DWMWA_USE_IMMERSIVE_DARK_MODE, ref useDarkMode, sizeof(int));
            }
        }
    }
}
