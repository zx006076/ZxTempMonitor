using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System.Collections.ObjectModel;
using System.Windows.Threading;
using TempMonitor.Helpers;
using TempMonitor.Services;

namespace TempMonitor.ViewModels
{
    public partial class TemperatureMonitorUCVM : ViewModelBase, IDisposable
    {
        private readonly DispatcherTimer _timer;
        public ObservableCollection<DeviceCardVM> DeviceData { get; } = [];

        private readonly DeviceService _deviceService;
        public TemperatureMonitorUCVM(DeviceService deviceService)
        {
            _deviceService = deviceService;

            foreach (var device in _deviceService.Devices)
            {
                DeviceData.Add(new DeviceCardVM
                {
                    DeviceId = device.DeviceId,
                    DeviceName = device.DeviceName,
                    Unit = device.TemperatureUnit,
                });
            }

            _timer = new DispatcherTimer
            {
                Interval = TimeSpan.FromSeconds(1)
            };

            _timer.Tick += Timer_Tick;

            _timer.Start();
        }

        private void Timer_Tick(object? sender, EventArgs e)
        {
            foreach (var vm in DeviceData)
            {
                var runtime = _deviceService.Devices
                    .FirstOrDefault(d => d.DeviceId == vm.DeviceId);

                if (runtime == null)
                {
                    continue;
                }

                vm.Temperature = runtime.Temperature;
                vm.IsOnline = runtime.IsOnline;
                vm.LastSuccessTime = runtime.LastSuccessTime;

                vm.IsHighTemperatureAlarm = runtime.IsHighTemperatureAlarm;
                vm.IsLowTemperatureAlarm = runtime.IsLowTemperatureAlarm;
            }

            OnlineDevicesCount = _deviceService.Devices.Count(d => d.IsOnline) + "/" + _deviceService.Devices.Count;
        }

        [ObservableProperty]
        private string onlineDevicesCount = string.Empty;

        [RelayCommand]
        private async Task ReloadDeviceListAsync() 
        {
            await _deviceService.ReloadAsync();

            DeviceData.Clear();

            foreach (var device in _deviceService.Devices)
            {
                DeviceData.Add(new DeviceCardVM
                {
                    DeviceId = device.DeviceId,
                    DeviceName = device.DeviceName,
                    Unit = device.TemperatureUnit,
                });
            }
        }
        public void Dispose()
        {
            _timer.Stop();
            _timer.Tick -= Timer_Tick;
        }

        //public TemperatureMonitorUCVM()
        //{
        //    DeviceData.Add(new DeviceCardVM { DeviceName = "设备1", Temperature = 35.6f, IsOnline = true }); 
        //    DeviceData.Add(new DeviceCardVM { DeviceName = "设备2", Temperature = 37.9f, IsOnline = true });
        //    DeviceData.Add(new DeviceCardVM { DeviceName = "设备3", Temperature = 33.1f, IsOnline = false });
        //    DeviceData.Add(new DeviceCardVM { DeviceName = "设备4", Temperature = 31.6f, IsOnline = true });
        //    DeviceData.Add(new DeviceCardVM { DeviceName = "设备1", Temperature = 35.6f, IsOnline = false });
        //    DeviceData.Add(new DeviceCardVM { DeviceName = "设备2", Temperature = 37.9f, IsOnline = true });
        //    DeviceData.Add(new DeviceCardVM { DeviceName = "设备3", Temperature = 33.1f, IsOnline = false });
        //    DeviceData.Add(new DeviceCardVM { DeviceName = "设备4", Temperature = 31.6f, IsOnline = true });
        //}
    }
}
