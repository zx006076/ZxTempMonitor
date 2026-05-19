using Accessibility;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using TempMonitor.ViewModels;

namespace TempMonitor.Views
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