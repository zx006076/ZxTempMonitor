namespace TempMonitor.Data.Entities.Enums
{
    public enum ModbusRegisterType
    {
        // 线圈状态
        Coil = 0,
        // 离散输入
        DiscreteInput = 1,
        // 输入寄存器
        InputRegister = 2,
        // 保持寄存器
        HoldingRegister = 3
    }
}
  