using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TempMonitor.Data.Entities
{
    public class TemperatureRecord
    {
        public long Id { get; set; }
        /// <summary>
        /// 对应的设备Id
        /// </summary>
        public int DeviceId { get; set; }
        /// <summary>
        /// 用于配置EFCore单向导航属性
        /// </summary>
        public Device? Device { get; set; }
        /// <summary>
        /// 温度值
        /// </summary>
        public double Temperature { get; set; }
        /// <summary>
        /// 时间戳
        /// </summary>
        public DateTime Timestamp { get; set; } = DateTime.Now;
    }
}
