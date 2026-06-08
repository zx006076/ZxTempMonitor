using TempMonitor.Data.Entities;

namespace TempMonitor.Services.Runtime
{
    public class DeviceRuntime
    {
        /// <summary>
        /// 设备id
        /// </summary>
        public int DeviceId { get; init; }
        /// <summary>
        /// 设备名称
        /// </summary>
        public string DeviceName { get; set; } = string.Empty;
        /// <summary>
        /// COM口名称
        /// </summary>
        public string PortName { get; init; } = string.Empty;
        /// <summary>
        /// 从站地址
        /// </summary>
        public byte SlaveId { get; init; }
        /// <summary>
        /// 点位列表
        /// </summary>
        public List<ModbusPoint> Points { get; set; } = new List<ModbusPoint>();
        /// <summary>
        /// 当前温度值
        /// </summary>
        public float Temperature { get; set; }
        /// <summary>
        /// 温度单位
        /// </summary>
        public string TemperatureUnit { get; init; } = "";


        /// <summary>
        /// 设备在线状态
        /// </summary>
        public bool IsOnline { get; set; }
        /// <summary>
        /// 连续失败次数
        /// </summary>
        public int ConsecutiveFailures { get; set; }
        /// <summary>
        /// 最后成功通讯时间
        /// </summary>
        public DateTime? LastSuccessTime { get; set; }
        /// <summary>
        /// 最后一次通讯异常时间
        /// </summary>
        public DateTime? LastFailureTime { get; set; }
        /// <summary>
        /// 下次尝试重新连接时间
        /// </summary>
        public DateTime? NextRetryTime { get; set; }


        /// <summary>
        /// 最后一次记录的变化过大温度
        /// </summary>
        public float? LastChangeRecordTemperature { get; set; }
        /// <summary>
        /// 最后一次记录温度快照的时间
        /// </summary>
        public DateTime? LastSnapshotTime { get; set; }


        /// <summary>
        /// 是否处于高温报警状态
        /// </summary>
        public bool IsHighTemperatureAlarm { get; set; }
        /// <summary>
        /// 是否处于低温报警状态
        /// </summary>
        public bool IsLowTemperatureAlarm { get; set; }
    }
}
