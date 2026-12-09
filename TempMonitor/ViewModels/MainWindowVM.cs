using CommunityToolkit.Mvvm.ComponentModel;
using Microsoft.Extensions.DependencyInjection;
using System.Windows.Threading;
using TempMonitor.Helpers;
using TempMonitor.Navigation;
using TempMonitor.Services;
using TempMonitor.Views.UserControls;

namespace TempMonitor.ViewModels
{
    public partial class MainWindowVM : ViewModelBase
    {
        public IReadOnlyList<NavigationItem> Menus { get; } =
        [
            new("👀 实时监控", typeof(TemperatureMonitorUCVM)),
            new("🚨 报警记录",typeof(AlarmRecordUCVM)),
            new("🤖 设备管理", typeof(DeviceManagementUCVM)),
            new("📈 历史曲线",typeof(HistoryCurveUCVM)),
            new("TCP通信测试界面",typeof(TcpDebugUCVM)),
        ];

        [ObservableProperty]
        private NavigationItem? selectedMenu;

        [ObservableProperty]
        private ViewModelBase? currentViewModel;

        private readonly NavigationService _navigationService;

        public MainWindowVM(NavigationService navigationService)
        {
            _navigationService = navigationService;

            SelectedMenu = Menus.First();
        }

        partial void OnSelectedMenuChanged(NavigationItem? value)
        {
            if (value == null)
            {
                return;
            }

            _navigationService.NavigateTo(value.ViewModelType);

            CurrentViewModel = _navigationService.CurrentViewModel;
        }
    }  
}
