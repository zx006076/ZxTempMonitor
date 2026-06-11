using System.Windows;
using System.Windows.Controls;
using TempMonitor.ViewModels;

namespace TempMonitor.Views.UserControls
{
    /// <summary>
    /// HistoryTrendCurve.xaml 的交互逻辑
    /// </summary>
    public partial class HistoryCurveUC : UserControl
    {
        public HistoryCurveUC()
        {
            InitializeComponent();
        }

        private async void UserControl_Loaded(object sender, RoutedEventArgs e)
        {
            if (DataContext is HistoryCurveUCVM vm)
            {
                await vm.LoadDeviceListAsync();
            }
        }

    }
}
