using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TempMonitor.Data.Entities;

namespace TempMonitor.Services.Interface
{
    public interface IModbusService 
    {
        /// <summary>
        /// 获取当前连接状态。
        /// </summary>
        bool IsConnected { get; }
        /// <summary>
        /// 连接到指定的COM口
        /// </summary>
        /// <param name="portName">串口名称</param>
        Task ConnectAsync(string portName, CancellationToken cancellationToken = default);
        /// <summary>
        /// 断开当前连接。
        /// </summary>
        Task DisconnectAsync(CancellationToken cancellationToken = default);
        /// <summary>
        /// 读保持寄存器
        /// </summary>
        /// <param name="slaveId">从站Id</param>
        /// <param name="startAddress">起始地址</param>
        /// <param name="numberOfPoints">取的寄存器数量</param>
        /// <returns>寄存器原始值数组</returns>
        Task<ushort[]> ReadHoldingRegistersAsync(byte slaveId, ushort startAddress, ushort numberOfPoints, CancellationToken cancellationToken = default);
        /// <summary>
        /// 写单个保持寄存器
        /// </summary>
        /// <param name="slaveId">从站Id</param>
        /// <param name="startAddress">寄存器地址</param>
        /// <param name="value">待写入的值</param>
        Task WriteSingleRegisterAsync(byte slaveId, ushort startAddress, ushort value, CancellationToken cancellationToken = default);
        /// <summary>
        /// 写多个保持寄存器
        /// </summary>
        /// <param name="slaveId">从站Id</param>
        /// <param name="startAddress">起始地址</param>
        /// <param name="values">待写入的值数组</param>
        Task WriteMultipleRegistersAsync(byte slaveId, ushort startAddress, ushort[] values, CancellationToken cancellationToken = default);
        /// <summary>
        /// 读单个保持寄存器并转换为浮点数
        /// </summary>
        /// <param name="slaveId">从站Id</param>
        /// <param name="startAddress">寄存器地址</param>
        /// <returns>浮点数值</returns>
        Task<float> ReadFloatAsync(byte slaveId, ushort startAddress, CancellationToken cancellationToken = default);
        /// <summary>
        /// 使用浮点数写单个保持寄存器
        /// </summary>
        /// <param name="slaveId">从站Id</param>
        /// <param name="startAddress">起始地址</param>
        /// <param name="value">待写入的值</param>
        Task WriteFloatAsync(byte slaveId, ushort startAddress, float value, CancellationToken cancellationToken = default);
    }
}
