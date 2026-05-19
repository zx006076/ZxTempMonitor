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
        private Device? _currentDevice;

        private readonly SemaphoreSlim _semaphore = new(1, 1);

        private readonly SerialPortManager _serialPortManager;
        private readonly ILogger<ModbusRtuService> _logger;
        public ModbusRtuService(ILogger<ModbusRtuService> logger, SerialPortManager serialPortManager)
        {
            _serialPortManager = serialPortManager;
            _logger = logger;
        }
        public bool IsConnected => _serialPortManager.IsOpen;
        public async Task ConnectAsync(Device device, CancellationToken cancellationToken = default)
        {
            ThrowIfDisposed();

            cancellationToken.ThrowIfCancellationRequested();

            bool lockTaken = false;

            try
            {
                await _semaphore.WaitAsync(cancellationToken);
                lockTaken = true;

                IModbusMaster? master = null;

                DisconnectInternal();

                using var scop = BeginDeviceScope(device);
                _logger.LogInformation("开始连接设备");

                try
                {
                    _serialPortManager.Open(device);

                    var adapter = new SerialPortAdapter(_serialPortManager.Port);

                    var loggingAdapter = new LoggingStreamResource(adapter, _logger);

                    var factory = new ModbusFactory();

                    master = factory.CreateRtuMaster(loggingAdapter);

                    master.Transport.ReadTimeout = _serialPortManager.Port.ReadTimeout;
                    master.Transport.WriteTimeout = _serialPortManager.Port.WriteTimeout;
                    master.Transport.Retries = 2;
                    master.Transport.WaitToRetryMilliseconds = 300;

                    _master = master;
                    _currentDevice = device;

                    _logger.LogInformation("设备连接成功");
                }
                catch (Exception ex)
                {
                    master?.Dispose();
                    _serialPortManager.Close();
                    _logger.LogError(ex, "设备连接失败");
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
            using var scope = BeginDeviceScope(_currentDevice);

            if (_currentDevice != null)
            {
                _logger.LogInformation("正在断开设备连接");
            }

            _master?.Dispose();
            _master = null;

            if (_serialPortManager.IsOpen)
            {
                _serialPortManager.Close();
            }
            _currentDevice = null;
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

        public async Task<float> ReadFloatAsync(ushort startAddress, CancellationToken cancellationToken = default)
        {
            ushort[] registers = await ReadHoldingRegistersAsync(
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
        public async Task WriteFloatAsync(ushort startAddress,float value,CancellationToken cancellationToken = default) 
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
                startAddress,
                registers,
                cancellationToken);

            _logger.LogDebug("写入浮点数 Start={Start} Value={Value}",
                startAddress, value);
        }

        public async Task<ushort[]> ReadHoldingRegistersAsync(ushort startAddress, ushort numberOfPoints, CancellationToken cancellationToken = default)
        {
            ThrowIfDisposed();
            bool lockTaken = false;

            try
            {
                await _semaphore.WaitAsync(cancellationToken);
                lockTaken = true;

                if (_master == null || _currentDevice == null || !_serialPortManager.IsOpen)
                {
                    throw new InvalidOperationException("未连接 Modbus 设备");
                }
                using var scope = BeginDeviceScope(_currentDevice);

                _logger.LogDebug("开始读取保持寄存器 Start={Start} Count={Count}",
                    startAddress,
                    numberOfPoints);

                var results = await _master.ReadHoldingRegistersAsync(
                    _currentDevice.SlaveId,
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
        public async Task WriteSingleRegisterAsync(ushort startAddress, ushort value, CancellationToken cancellationToken = default)
        {
            ThrowIfDisposed();
            bool lockTaken = false;

            try
            {
                await _semaphore.WaitAsync(cancellationToken);
                lockTaken = true;

                if (_master == null || _currentDevice == null || !_serialPortManager.IsOpen)
                {
                    throw new InvalidOperationException("未连接 Modbus 设备");
                }

                using var scope = BeginDeviceScope(_currentDevice);

                _logger.LogDebug("开始写单个寄存器 Start={Start} Value={Value}",
                    startAddress,
                    value);

                await _master.WriteSingleRegisterAsync(
                    _currentDevice.SlaveId,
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
        public async Task WriteMultipleRegistersAsync(ushort startAddress, ushort[] values, CancellationToken cancellationToken = default) 
        {
            ThrowIfDisposed();
            bool lockTaken = false;

            try
            {
                await _semaphore.WaitAsync(cancellationToken);
                lockTaken = true;

                if (_master == null || _currentDevice == null || !_serialPortManager.IsOpen)
                {
                    throw new InvalidOperationException("未连接设备");
                }

                using var scope = BeginDeviceScope(_currentDevice);

                _logger.LogDebug("开始写多个寄存器 Start={Start} Count={Count} Values={Value}",
                    startAddress,
                    (ushort)values.Length,
                    string.Join(",", values));

                await _master.WriteMultipleRegistersAsync(
                    _currentDevice.SlaveId,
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
        private IDisposable? BeginDeviceScope(Device? device)
        {
            if (device == null)
            {
                return null;
            }

            return _logger.BeginScope(new Dictionary<string, object>
            {
                ["Port"] = device.PortName,
                ["SlaveId"] = device.SlaveId
            });
        }
    }
}
