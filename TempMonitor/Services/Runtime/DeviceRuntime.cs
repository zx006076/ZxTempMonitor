using CommunityToolkit.Mvvm.ComponentModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TempMonitor.Data.Entities;

namespace TempMonitor.Services.Runtime
{
    public class DeviceRuntime
    {
        public int DeviceId { get; init; }
        public string DeviceName { get; set; } = string.Empty;
        public string PortName { get; init; } = string.Empty;
        public byte SlaveId { get; init; }
        public List<ModbusPoint> Points { get; set; } = new List<ModbusPoint>();
        public float Temperature { get; set; }
        public string TemperatureUnit { get; init; } = "";
        public bool IsOnline { get; set; }
        public float? LastChangeRecordTemperature { get; set; }
        public DateTime? LastSnapshotTime { get; set; }
        public DateTime LastUpdateTime { get; set; }
    }
}
