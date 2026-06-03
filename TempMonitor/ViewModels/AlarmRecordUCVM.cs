using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using HandyControl.Controls;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TempMonitor.Data.Entities;
using TempMonitor.Data.Entities.Enums;
using TempMonitor.Helpers;
using TempMonitor.Services.Interface;

namespace TempMonitor.ViewModels
{
    public partial class AlarmRecordUCVM : ViewModelBase
    {
        private readonly IRepository _repository;
        public AlarmRecordUCVM(IRepository repository)
        {
            _repository = repository;

            StartTime = DateTime.Today;
            EndTime = DateTime.Now;
        }
        public ObservableCollection<Device> Devices { get; } = [];

        [ObservableProperty]
        private Device? selectedDevice;
        public ObservableCollection<string> AlarmTypes { get; } = [
                "全部类型",
                "高温报警",
                "低温报警"
            ];

        [ObservableProperty]
        private string? selectedAlarmType = "全部类型";

        // 开始时间
        [ObservableProperty]
        private DateTime? startTime;

        // 结束时间
        [ObservableProperty]
        private DateTime? endTime;

        public ObservableCollection<AlarmRecordDto> AlarmRecords { get; } = new();

        [RelayCommand]
        private async Task SearchAsync() 
        {
            if (StartTime is null)
            {
                Growl.Warning("请选择开始时间");
                return;
            }

            if (EndTime is null)
            {
                Growl.Warning("请选择结束时间");
                return;
            }
            if (StartTime > EndTime)
            {
                Growl.Warning("开始时间不能大于结束时间");
                return;
            }

            AlarmType? alarmType = null;

            if (SelectedAlarmType == "高温报警")
            {
                alarmType = AlarmType.HighTemperature;
            }
            else if (SelectedAlarmType == "低温报警")
            {
                alarmType = AlarmType.LowTemperature;
            }

            var records = await _repository.GetAlarmRecordsAsync(
                SelectedDevice?.Id == 0 ? null : SelectedDevice?.Id,
                alarmType,
                StartTime.Value,
                EndTime.Value);

            AlarmRecords.Clear();

            foreach (var record in records) 
            {
                AlarmRecords.Add(
                    new AlarmRecordDto
                    {
                        DeviceName = record.Device.DeviceName,
                        AlarmType = record.AlarmType,
                        Temperature = record.Temperature,
                        AlarmTime = record.AlarmTime
                    }
                );
            }
        }
        public async Task LoadDeviceListAsync()
        {
            Devices.Clear();

            var allDevice = new Device { Id = 0, DeviceName = "全部设备" };

            Devices.Add(allDevice);

            var devices = await _repository.GetDevicesAsync();

            foreach (Device device in devices)
            {
                Devices.Add(device);
            }

            SelectedDevice = allDevice;
        }
    }
}
