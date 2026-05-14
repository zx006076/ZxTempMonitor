using CommunityToolkit.Mvvm.ComponentModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TempMonitor.Services.Implementation;
using TempMonitor.Services.Interface;

namespace TempMonitor.ViewModels
{
    public partial class MainWindowVM : ObservableObject
    {
        private readonly DeviceService _deviceService;
        public MainWindowVM(DeviceService deviceService)
        {
            _deviceService = deviceService;
        }

        [ObservableProperty]
        [NotifyPropertyChangedFor(nameof(DeviceStatusText))]
        private int onlineDeviceCount;

        [ObservableProperty]
        [NotifyPropertyChangedFor(nameof(DeviceStatusText))]
        private int totalDeviceCount;

        public string DeviceStatusText =>
            $"{OnlineDeviceCount}/{TotalDeviceCount}";
    }  
}
