using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TempMonitor.Data.Entities.Enums
{
    public enum ModbusRegisterType
    {
        Coil = 0,
        DiscreteInput = 1,
        InputRegister = 2,
        HoldingRegister = 3
    }
}
