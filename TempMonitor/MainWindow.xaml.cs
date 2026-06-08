using System.Windows;
using TempMonitor.ViewModels;

namespace TempMonitor
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private readonly MainWindowVM _mainWindowVM;
        public MainWindow(MainWindowVM mainWindowVM)
        {
            InitializeComponent();

            _mainWindowVM = mainWindowVM;
            DataContext = _mainWindowVM;
        }
    }
}