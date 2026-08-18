using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Interop;
using System.Windows.Media.Animation;

namespace ZZZ_PS_Launcher
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        private void OnButtonEnter(object sender, MouseEventArgs e)
        {
            
        }

        private void OnButtonLeave(object sender, MouseEventArgs e)
        {
            
        }

        private void OnClosed(object sender, EventArgs e)
        {
            if (DataContext is MainWindowVM vm)
            {
                vm.OnClosed();
            }
        }
    }
}