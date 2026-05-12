using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TempMonitor.Data.Entities;

namespace TempMonitor.Services.Interface
{
    public interface IModbusService : IDisposable
    {
        /// <summary>
        /// 获取当前连接状态。
        /// </summary>
        bool IsConnected { get; }
        /// <summary>
        /// 连接到指定的Modbus从站设备。
        /// </summary>
        /// <param name="ipAddress">IP地址</param>
        /// <returns>表示异步操作的任务</returns>
        Task ConnectAsync(Device device, CancellationToken cancellationToken = default);
        /// <summary>
        /// 断开当前连接。
        /// </summary>
        void Disconnect();
        /// <summary>
        /// 读保持寄存器
        /// </summary>
        /// <param name="startAddress">起始地址</param>
        /// <param name="numberOfPoints">取的寄存器数量</param>
        /// <returns>寄存器原始值数组</returns>
        Task<ushort[]> ReadHoldingRegistersAsync(ushort startAddress, ushort numberOfPoints, CancellationToken cancellationToken = default);
        /// <summary>
        /// 写单个保持寄存器
        /// </summary>
        /// <param name="startAddress">寄存器地址</param>
        /// <param name="value">待写入的值</param>
        Task WriteSingleRegisterAsync(ushort startAddress, ushort value, CancellationToken cancellationToken = default);
        /// <summary>
        /// 写多个保持寄存器
        /// </summary>
        /// <param name="startAddress">起始地址</param>
        /// <param name="values">待写入的值数组</param>
        Task WriteMultipleRegistersAsync(ushort startAddress, ushort[] values, CancellationToken cancellationToken = default);
        /// <summary>
        /// 读单个保持寄存器并转换为浮点数
        /// </summary>
        /// <param name="startAddress">寄存器地址</param>
        /// <returns>浮点数值</returns>
        Task<float> ReadFloatAsync(ushort startAddress, CancellationToken cancellationToken = default);
        /// <summary>
        /// 使用浮点数写单个保持寄存器
        /// </summary>
        /// <param name="startAddress">起始地址</param>
        /// <param name="value">待写入的值</param>
        Task WriteFloatAsync(ushort startAddress, float value, CancellationToken cancellationToken = default);
    }
}
