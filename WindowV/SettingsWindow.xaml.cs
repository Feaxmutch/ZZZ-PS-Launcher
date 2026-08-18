using System.Windows;

namespace ZZZ_PS_Launcher
{
    /// <summary>
    /// Логика взаимодействия для ProfileSelector.xaml
    /// </summary>
    public partial class SettingsWindow : Window
    {
        public SettingsWindow()
        {
            InitializeComponent();
        }

        private void OnClosed(object sender, EventArgs e)
        {
            if (DataContext is SettingsWindowVM vm)
            {
                vm.OnClosed();
            }

            if (Owner != null && Owner.IsVisible)
            {
                Owner.Activate();
            }
        }
    }
}
