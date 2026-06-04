using CommunityToolkit.Mvvm.ComponentModel;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel.DataAnnotations;
using System.IO.Ports;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TempMonitor.ViewModels
{
    public partial class DeviceEditVM : ObservableValidator
    {
        [ObservableProperty]
        private string deviceName;

        [ObservableProperty]
        private string? selectedPortName;

        [ObservableProperty]
        [NotifyDataErrorInfo]
        [Range(1, 247,ErrorMessage = "从站地址必须在1~247之间")]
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
