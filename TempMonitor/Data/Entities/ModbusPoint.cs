using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;
using TempMonitor.Data.Entities.Enums;

namespace TempMonitor.Data.Entities
{
    public class ModbusPoint
    {
        public int Id { get; set; } 
        /// <summary>
        /// 对应的设备Id
        /// </summary>
        public int DeviceId { get; set; }
        /// <summary>
        /// 用于配置EFCore单向导航属性
        /// </summary>
        public Device Device { get; set; }
        /// <summary>
        /// 点位名称
        /// </summary>        
        public string PointName { get; set; }
        /// <summary>
        /// PLC地址
        /// </summary>
        public ushort Address { get; set; }
        /// <summary>
        /// 寄存器类型
        /// </summary>
        public ModbusRegisterType RegisterType { get; set; }
        /// <summary>
        /// 数据类型
        /// </summary>
        public ModbusDataType DataType { get; set; }
        /// <summary>
        /// 是否启用
        /// </summary>
        public bool IsEnabled { get; set; } = true;
        /// <summary>
        /// 数据单位（可选）
        /// </summary>
        public string? Unit { get; set; }

    }
}
