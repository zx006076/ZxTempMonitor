using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TempMonitor.Data.Entities.Enums;

namespace TempMonitor.Data.Entities
{
    public class AlarmRecord 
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
        /// 报警类型
        /// </summary>
        public AlarmType AlarmType { get; set; }
        /// <summary>
        /// 温度值
        /// </summary>
        public float Temperature { get; set; }
        /// <summary>
        /// 报警时间
        /// </summary>
        public DateTime AlarmTime { get; set; }
    }
}
