using CommunityToolkit.Mvvm.ComponentModel;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.IO.Ports;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TempMonitor.ViewModels
{
    public partial class DeviceEditVM : ObservableObject
    {
        [ObservableProperty]
        private string deviceName;

        [ObservableProperty]
        private string? selectedPortName;

        [ObservableProperty]
        private byte slaveId;
        public ObservableCollection<string> PortNames { get; } = new();
        public DeviceEditVM()
        {
            foreach (string port in SerialPort.GetPortNames())
            {
                PortNames.Add(port);
            }
        }
    }
}
