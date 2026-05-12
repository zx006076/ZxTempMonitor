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
        public int DeviceId { get; set; }
        public Device Device { get; set; }
        public double Temperature { get; set; }
        public DateTime Timestamp { get; set; }
    }
}
