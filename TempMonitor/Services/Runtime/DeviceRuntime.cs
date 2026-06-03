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
        //设备id
        public int DeviceId { get; init; }
        //设备名称
        public string DeviceName { get; set; } = string.Empty;
        //串口名称
        public string PortName { get; init; } = string.Empty;
        //从站Id
        public byte SlaveId { get; init; }
        //点列表
        public List<ModbusPoint> Points { get; set; } = new List<ModbusPoint>();
        //当前温度
        public float Temperature { get; set; }
        //温度单位
        public string TemperatureUnit { get; init; } = "";
        //在线状态
        public bool IsOnline { get; set; }
        //最后一次记录的变化过大温度
        public float? LastChangeRecordTemperature { get; set; }
        //最后一次记录温度快照的时间
        public DateTime? LastSnapshotTime { get; set; }
        //是否处于高温报警状态
        public bool IsHighTemperatureAlarm { get; set; }
        //是否处于低温报警状态
        public bool IsLowTemperatureAlarm { get; set; }
        //最后一次更新运行时数据的时间
        public DateTime LastUpdateTime { get; set; }
    }
}
