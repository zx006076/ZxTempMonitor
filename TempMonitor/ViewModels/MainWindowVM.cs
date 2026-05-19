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
using TempMonitor.Services.Implementation;
using TempMonitor.Services.Interface;

namespace TempMonitor.ViewModels
{
    public partial class MainWindowVM : ViewModelBase
    {
        public IReadOnlyList<NavigationItem> Menus { get; } =
        [
            new("实时监控", typeof(TemperatureMonitorUCVM)),
        ];
        [ObservableProperty]
        private NavigationItem? selectedMenu;
        [ObservableProperty]
        private ViewModelBase? currentViewModel;


        private readonly DispatcherTimer _timer;

        private readonly IServiceProvider _serviceProvider;
        private readonly DeviceService _deviceService;
        public MainWindowVM(IServiceProvider serviceProvider, DeviceService deviceService)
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
        [ObservableProperty]
        private DateTime currentTime = DateTime.Now;

        [ObservableProperty]
        [NotifyPropertyChangedFor(nameof(DeviceStatusText))]
        private int onlineDeviceCount;

        [ObservableProperty]
        [NotifyPropertyChangedFor(nameof(DeviceStatusText))]
        private int totalDeviceCount;

        public string DeviceStatusText =>
            $"{OnlineDeviceCount}/{TotalDeviceCount}";

        private void Timer_Tick(object? sender, EventArgs e)
        {
            CurrentTime = DateTime.Now;
            OnlineDeviceCount = _deviceService.OnlineDeviceCount;
            TotalDeviceCount = _deviceService.TotalDeviceCount;
        }

        partial void OnSelectedMenuChanged(NavigationItem? value)
        {
            if (value == null)
            {
                return;
            }
            CurrentViewModel = (ViewModelBase)_serviceProvider.GetRequiredService(value.ViewModelType);
        }
    }  
}
