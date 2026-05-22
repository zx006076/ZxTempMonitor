using CommunityToolkit.Mvvm.ComponentModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TempMonitor.Data.Entities
{
    public class Device : ObservableObject
    {
        /// <summary>
        /// 设备Id
        /// </summary>
        public int Id { get; set; }

        private string deviceName;
        /// <summary>
        /// 设备名称
        /// </summary>
        public string DeviceName
        {
            get => deviceName;
            set => SetProperty(ref deviceName, value);
        }

        private string portName;
        /// <summary>
        /// 端口名称
        /// </summary>
        public string PortName
        {
            get => portName;
            set => SetProperty(ref portName, value);
        }

        private byte slaveId;
        /// <summary>
        /// 从站Id
        /// </summary>
        public byte SlaveId
        {
            get => slaveId;
            set => SetProperty(ref slaveId, value);
        }

        /// <summary>
        /// 设备创建时间
        /// </summary>
        public DateTime CreatedTime { get; set; } = DateTime.Now;
        /// <summary>
        /// 设备的有哪些PLC点位
        /// </summary>
        public ICollection<ModbusPoint> ModbusPoints { get; set; } = new List<ModbusPoint>();
    }
}
