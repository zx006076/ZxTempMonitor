using Microsoft.EntityFrameworkCore.Migrations;
using Microsoft.EntityFrameworkCore.Query.Internal;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Microsoft.Win32;
using NModbus;
using NModbus.Device;
using NModbus.Serial;
using Serilog.Core;
using SQLitePCL;
using System;
using System.Collections.Generic;
using System.IO.Ports;
using System.Linq;
using System.Security.Cryptography.Xml;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using TempMonitor.Data.Entities;
using TempMonitor.Helpers;
using TempMonitor.Services.Interface;

namespace TempMonitor.Services.Implementation
{
    public class ModbusRtuService : IModbusService,IDisposable
    {
        private IModbusMaster? _master;

        private readonly SemaphoreSlim _semaphore = new(1, 1);

        private readonly SerialPortManager _serialPortManager;
        private readonly ILogger<ModbusRtuService> _logger;
        public ModbusRtuService(ILogger<ModbusRtuService> logger, SerialPortManager serialPortManager)
        {
            _serialPortManager = serialPortManager;
            _logger = logger;
        }
        public bool IsConnected => _serialPortManager.IsOpen;

        public async Task ConnectAsync(string portName, CancellationToken cancellationToken = default)
        {
            if (_serialPortManager.IsOpen && _serialPortManager.Port.PortName == portName)
            {
                return;
            }

            ThrowIfDisposed();

            cancellationToken.ThrowIfCancellationRequested();

            bool lockTaken = false;

            try
            {
                await _semaphore.WaitAsync(cancellationToken);
                lockTaken = true;

                IModbusMaster? master = null;

                DisconnectInternal();

                try
                {
                    _serialPortManager.Open(portName);

                    var adapter = new SerialPortAdapter(_serialPortManager.Port);

                    var loggingAdapter = new LoggingStreamResource(adapter, _logger);

                    var factory = new ModbusFactory();

                    master = factory.CreateRtuMaster(loggingAdapter);

                    master.Transport.ReadTimeout = _serialPortManager.Port.ReadTimeout;
                    master.Transport.WriteTimeout = _serialPortManager.Port.WriteTimeout;
                    master.Transport.Retries = 2;
                    master.Transport.WaitToRetryMilliseconds = 300;

                    _master = master;
                }
                catch (Exception ex)
                {
                    master?.Dispose();
                    _serialPortManager.Close();
                    _logger.LogError(ex, "Modbus RTU 初始化失败 {PortName}", portName);
                    throw;
                }
            }
            finally
            {
                if (lockTaken)
                {
                    _semaphore.Release();
                }
            }

        }
        public async Task DisconnectAsync(CancellationToken cancellationToken = default)
        {
            ThrowIfDisposed();
            bool lockTaken = false;

            try
            {
                await _semaphore.WaitAsync(cancellationToken);

                lockTaken = true;
                DisconnectInternal();
            }
            finally
            {
                if (lockTaken)
                {
                    _semaphore.Release();
                }
            }
        }
        private void DisconnectInternal()
        {
            _master?.Dispose();
            _master = null;

            if (_serialPortManager.IsOpen)
            {
                _serialPortManager.Close();
            }
        }

        private bool _disposed;
        private void ThrowIfDisposed()
        {
            ObjectDisposedException.ThrowIf(_disposed, this);
        }
        public void Dispose()
        {
            if (_disposed)
            {
                return;
            }

            _disposed = true;

            DisconnectInternal();

            _semaphore.Dispose();
        }

        public async Task<float> ReadFloatAsync(byte slaveId, ushort startAddress, CancellationToken cancellationToken = default)
        {
            ushort[] registers = await ReadHoldingRegistersAsync(
                slaveId,
                startAddress,
                2,
                cancellationToken);

            byte[] bytes = [
                (byte)(registers[0] >> 8),
                (byte)(registers[0] & 0xFF),

                (byte)(registers[1] >> 8),
                (byte)(registers[1] & 0xFF)];

            if (BitConverter.IsLittleEndian)
            {
                Array.Reverse(bytes);
            }
            float value = BitConverter.ToSingle(bytes, 0);

            _logger.LogDebug("读取浮点数 Address={Address} Value={Value}",
                startAddress,
                value);

            return value;
        }
        public async Task WriteFloatAsync(byte slaveId, ushort startAddress,float value,CancellationToken cancellationToken = default) 
        {
            byte[] bytes = BitConverter.GetBytes(value);

            if (BitConverter.IsLittleEndian)
            {
                Array.Reverse(bytes);
            }

            ushort[] registers = [
                (ushort)((bytes[0] << 8) | bytes[1]),
                (ushort)((bytes[2] << 8) | bytes[3])];

            await WriteMultipleRegistersAsync(
                slaveId,
                startAddress,
                registers,
                cancellationToken);

            _logger.LogDebug("写入浮点数 Start={Start} Value={Value}",
                startAddress, value);
        }

        public async Task<ushort[]> ReadHoldingRegistersAsync(byte slaveId, ushort startAddress, ushort numberOfPoints, CancellationToken cancellationToken = default)
        {
            ThrowIfDisposed();
            bool lockTaken = false;

            try
            {
                await _semaphore.WaitAsync(cancellationToken);
                lockTaken = true;

                if (_master == null || !_serialPortManager.IsOpen)
                {
                    throw new InvalidOperationException("未连接 Modbus 设备");
                }
                using var scope = BeginModbusScope(slaveId);

                _logger.LogDebug("开始读取保持寄存器 Start={Start} Count={Count}",
                    startAddress,
                    numberOfPoints);

                var results = await _master.ReadHoldingRegistersAsync(
                    slaveId,
                    startAddress,
                    numberOfPoints);

                _logger.LogDebug("读取成功 Values={Values}",
                    string.Join(",", results));

                return results;
            }
            finally 
            {
                if (lockTaken)
                {
                    _semaphore.Release();
                }
            }
        }
        public async Task WriteSingleRegisterAsync(byte slaveId, ushort startAddress, ushort value, CancellationToken cancellationToken = default)
        {
            ThrowIfDisposed();
            bool lockTaken = false;

            try
            {
                await _semaphore.WaitAsync(cancellationToken);
                lockTaken = true;

                if (_master == null || !_serialPortManager.IsOpen)
                {
                    throw new InvalidOperationException("未连接 Modbus 设备");
                }

                using var scope = BeginModbusScope(slaveId);

                _logger.LogDebug("开始写单个寄存器 Start={Start} Value={Value}",
                    startAddress,
                    value);

                await _master.WriteSingleRegisterAsync(
                    slaveId,
                    startAddress,
                    value);

                _logger.LogDebug("写入成功 Start={Start}",
                    startAddress);
            }
            finally
            {
                if (lockTaken)
                {
                    _semaphore.Release();
                }
            }
        }
        public async Task WriteMultipleRegistersAsync(byte slaveId, ushort startAddress, ushort[] values, CancellationToken cancellationToken = default) 
        {
            ThrowIfDisposed();
            bool lockTaken = false;

            try
            {
                await _semaphore.WaitAsync(cancellationToken);
                lockTaken = true;

                if (_master == null || !_serialPortManager.IsOpen)
                {
                    throw new InvalidOperationException("未连接设备");
                }

                using var scope = BeginModbusScope(slaveId);

                _logger.LogDebug("开始写多个寄存器 Start={Start} Count={Count} Values={Value}",
                    startAddress,
                    (ushort)values.Length,
                    string.Join(",", values));

                await _master.WriteMultipleRegistersAsync(
                    slaveId,
                    startAddress,
                    values);

                _logger.LogDebug("写入成功 Start={Start} Count={Count}",
                    startAddress, (ushort)values.Length);
            }
            finally
            {
                if (lockTaken)
                {
                    _semaphore.Release();
                }
            }
        }
        private IDisposable? BeginModbusScope(byte slaveId)
        {
            return _logger.BeginScope(new Dictionary<string, object>
            {
                ["Port"] = _serialPortManager.Port.PortName,
                ["SlaveId"] = slaveId
            });
        }
    }
}
