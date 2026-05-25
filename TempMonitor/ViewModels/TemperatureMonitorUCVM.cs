using CommunityToolkit.Mvvm.ComponentModel;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Threading;
using TempMonitor.Data.Entities;
using TempMonitor.Helpers;
using TempMonitor.Services.Implementation;
using TempMonitor.Services.Runtime;

namespace TempMonitor.ViewModels
{
    public partial class TemperatureMonitorUCVM : ViewModelBase
    {
        private readonly DispatcherTimer _timer;
        public ObservableCollection<DeviceCardVM> DeviceData { get; } = [];

        private readonly DeviceService _deviceService;

        public TemperatureMonitorUCVM(DeviceService deviceService)
        {
            _deviceService = deviceService;

            _timer = new DispatcherTimer
            {
                Interval = TimeSpan.FromSeconds(1)
            };

            _timer.Tick += Timer_Tick;

            _timer.Start();
        }

        private void Timer_Tick(object? sender, EventArgs e)
        {
            throw new NotImplementedException();
        }

        public TemperatureMonitorUCVM()
        {
            DeviceData.Add(new DeviceCardVM { DeviceName = "设备1", Temperature = 35.6f, IsOnline = true }); 
            DeviceData.Add(new DeviceCardVM { DeviceName = "设备2", Temperature = 37.9f, IsOnline = true });
            DeviceData.Add(new DeviceCardVM { DeviceName = "设备3", Temperature = 33.1f, IsOnline = false });
            DeviceData.Add(new DeviceCardVM { DeviceName = "设备4", Temperature = 31.6f, IsOnline = true });
            DeviceData.Add(new DeviceCardVM { DeviceName = "设备1", Temperature = 35.6f, IsOnline = false });
            DeviceData.Add(new DeviceCardVM { DeviceName = "设备2", Temperature = 37.9f, IsOnline = true });
            DeviceData.Add(new DeviceCardVM { DeviceName = "设备3", Temperature = 33.1f, IsOnline = false });
            DeviceData.Add(new DeviceCardVM { DeviceName = "设备4", Temperature = 31.6f, IsOnline = true });
        }
    }
}
