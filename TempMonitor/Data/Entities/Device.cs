using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TempMonitor.Data.Entities
{
    public class Device
    {
        /// <summary>
        /// 设备Id
        /// </summary>
        public int Id { get; set; }
        /// <summary>
        /// 设备名称
        /// </summary>
        public string DeviceName { get; set; } 
        /// <summary>
        /// 端口名称
        /// </summary>
        public string PortName { get; set; }
        /// <summary>
        /// 从站Id
        /// </summary>
        public byte SlaveId { get; set; }
        /// <summary>
        /// 是否在线
        /// </summary>
        public bool IsOnline { get; set; }
        /// <summary>
        /// 设备创建时间
        /// </summary>
        public DateTime CreatedTime { get; set; }
        /// <summary>
        /// 设备的有哪些PLC点位
        /// </summary>
        public ICollection<ModbusPoint> ModbusPoints { get; set; } = new List<ModbusPoint>();
    }
}
