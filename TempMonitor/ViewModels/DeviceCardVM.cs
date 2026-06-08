using CommunityToolkit.Mvvm.ComponentModel;

namespace TempMonitor.ViewModels
{
    public partial class DeviceCardVM : ObservableObject
    {
        public int DeviceId { get; init; }

        [ObservableProperty]
        private string deviceName = string.Empty;

        [ObservableProperty]
        private float temperature;

        [ObservableProperty]
        private string unit = "";

        [ObservableProperty]
        [NotifyPropertyChangedFor(nameof(AlarmText))]
        private bool isOnline;

        [ObservableProperty]
        private DateTime? lastSuccessTime;

        [ObservableProperty]
        [NotifyPropertyChangedFor(nameof(AlarmText))]
        private bool isHighTemperatureAlarm;

        [ObservableProperty]
        [NotifyPropertyChangedFor(nameof(AlarmText))]
        private bool isLowTemperatureAlarm;
        public string AlarmText
        {
            get
            {
                if (!IsOnline) 
                {
                    return "设备离线";
                }

                if (IsHighTemperatureAlarm)
                {
                    return "高温报警";
                }

                if (IsLowTemperatureAlarm)
                {
                    return "低温报警";
                }

                return "温度正常";
            }
        }
    }
}
