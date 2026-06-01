using CommunityToolkit.Mvvm.ComponentModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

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
        private bool isOnline;

        [ObservableProperty]
        private DateTime lastUpdateTime;
    }
}
