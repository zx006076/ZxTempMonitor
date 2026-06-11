using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TempMonitor.ViewModels.DTOs
{
    public class TemperatureHistoryPointDto
    {
        public DateTime Time { get; init; }

        public double Temperature { get; init; }
    }
}
