using CommunityToolkit.Mvvm.ComponentModel;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Controls;
using System.Windows.Threading;
using TempMonitor.Data.Entities;
using TempMonitor.Helpers;
using TempMonitor.Navigation;
using TempMonitor.Services;
using TempMonitor.Services.Interface;

namespace TempMonitor.ViewModels
{
    public partial class MainWindowVM : ViewModelBase
    {
        public IReadOnlyList<NavigationItem> Menus { get; } =
        [
            new("👀 实时监控", typeof(TemperatureMonitorUCVM)),
            new("🤖 设备管理", typeof(DeviceManagementUCVM)),
            new("🚨 报警记录",typeof(AlarmRecordUCVM)),
        ];
        [ObservableProperty]
        private NavigationItem? selectedMenu;

        [ObservableProperty]
        private ViewModelBase? currentViewModel;

        [ObservableProperty]
        private DateTime currentTime = DateTime.Now;

        [ObservableProperty]
        private string onlineDevicesCount = string.Empty;

        private readonly DispatcherTimer _timer;

        private readonly IServiceProvider _serviceProvider;
        private readonly DeviceService _deviceService;
        public MainWindowVM(IServiceProvider serviceProvider,DeviceService deviceService)
        {
            _serviceProvider = serviceProvider;
            _deviceService = deviceService;

            SelectedMenu = Menus.First();

            _timer = new DispatcherTimer
            {
                Interval = TimeSpan.FromMilliseconds(1000)
            };
            _timer.Tick += Timer_Tick;

            _timer.Start();
        }


        private void Timer_Tick(object? sender, EventArgs e)
        {
            CurrentTime = DateTime.Now;

            OnlineDevicesCount = _deviceService.Devices.Count(d=>d.IsOnline) + "/" + _deviceService.Devices.Count;
        }

        partial void OnSelectedMenuChanged(NavigationItem? value)
        {
            if (value == null)
            {
                return;
            }
            if (CurrentViewModel is IDisposable disposable)
            {
                disposable.Dispose();
            }
            CurrentViewModel = (ViewModelBase)_serviceProvider.GetRequiredService(value.ViewModelType);
        }
    }  
}
