using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TempMonitor.Data.Entities
{
    public class Device
    {
        public int Id { get; set; }
        public string DeviceName { get; set; } 
        public string PortName { get; set; }
        public byte SlaveId { get; set; }
        public bool IsOnline { get; set; }
        public DateTime CreatedTime { get; set; }
    }
}
