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
using System.Threading.Tasks;
using TempMonitor.Data.Entities;
using TempMonitor.Helpers;
using TempMonitor.Services.Interface;

namespace TempMonitor.Services.Implementation
{
    public class ModbusService : IModbusService
    {
        private SerialPort _serialPort;
        private IModbusMaster _master;
        private Device? _currentDevice;
        public Device? CurrentDevice => _currentDevice;

        private readonly SemaphoreSlim _semaphore = new(1, 1);

        private readonly IConfiguration _configuration;
        private readonly ILogger<ModbusService> _logger;
        public ModbusService(ILogger<ModbusService> logger,IConfiguration configuration)
        {
            _configuration = configuration;
            _logger = logger;
        }
        public bool IsConnected => _serialPort?.IsOpen == true;

        public async Task ConnectAsync(Device device, CancellationToken cancellationToken = default)
        {
            cancellationToken.ThrowIfCancellationRequested();

            Disconnect();

            SerialPort serialPort = null;
            IModbusMaster master = null;


            using var scop = BeginDeviceScope(device);
            _logger.LogInformation("开始连接设备");

            try
            {
                await Task.Run(() =>
                {
                    cancellationToken.ThrowIfCancellationRequested();

                    serialPort = new SerialPort
                    {
                        PortName = device.PortName,
                        BaudRate = _configuration.GetValue<int>("SerialPorts:BaudRate", 9600),
                        Parity = _configuration.GetValue<Parity>("SerialPorts:Parity", Parity.None),
                        DataBits = _configuration.GetValue<int>("SerialPorts:DataBits", 8),
                        StopBits = _configuration.GetValue<StopBits>("SerialPorts:StopBits", StopBits.One),
                        ReadTimeout = _configuration.GetValue<int>("SerialPorts:ReadTimeout", 500),
                        WriteTimeout = _configuration.GetValue<int>("SerialPorts:WriteTimeout", 500)
                    };
                    serialPort.Open();

                }, cancellationToken);

                var adapter = new SerialPortAdapter(serialPort);

                var loggingAdapter = new LoggingStreamResource(adapter, _logger);

                var factory = new ModbusFactory();

                master = factory.CreateRtuMaster(loggingAdapter);

                master.Transport.ReadTimeout = serialPort.ReadTimeout;
                master.Transport.WriteTimeout = serialPort.WriteTimeout;
                master.Transport.Retries = 2;
                master.Transport.WaitToRetryMilliseconds = 300;

                _serialPort = serialPort;   
                _master = master;   
                _currentDevice = device;

                _logger.LogInformation("设备连接成功");
            }
            catch(Exception ex)
            {
                master?.Dispose();
                serialPort?.Dispose();
                _logger.LogError(ex, "设备连接失败");
                throw;
            }
        }
        public void Disconnect()
        {
            using var scope = BeginDeviceScope(_currentDevice);

            if (_currentDevice != null)
            {
                _logger.LogInformation("断开设备连接");
            }

            _master?.Dispose();
            _master = null;

            if (_serialPort != null)
            {
                try
                {
                    if (_serialPort.IsOpen)
                    {
                        _serialPort.Close();
                    }
                }
                catch (Exception ex)
                {
                    _logger.LogWarning(ex, "关闭串口时发生异常");
                }

                _serialPort.Dispose();
                _serialPort = null;
            }
            _currentDevice = null;
        }
        public void Dispose()
        {
            Disconnect();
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
            if(_master == null) 
            {
                throw new InvalidOperationException("未连接 Modbus 设备");
            }
            await _semaphore.WaitAsync(cancellationToken);

            using var scope = BeginDeviceScope(_currentDevice);

            _logger.LogDebug("开始读取保持寄存器 Start={Start} Count={Count}",
                startAddress,
                numberOfPoints);

            try
            {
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
                _semaphore.Release();
            }
        }
        public async Task WriteSingleRegisterAsync(ushort startAddress, ushort value, CancellationToken cancellationToken = default)
        {
            if (_master == null)
            {
                throw new InvalidOperationException("未连接 Modbus 设备");
            }
            await _semaphore.WaitAsync(cancellationToken);

            using var scope = BeginDeviceScope(_currentDevice);

            _logger.LogDebug("开始写单个寄存器 Start={Start} Value={Value}",
                startAddress,
                value);

            try
            {
                await _master.WriteSingleRegisterAsync(
                    _currentDevice.SlaveId,
                    startAddress,
                    value);

                _logger.LogDebug("写入成功 Start={Start}",
                    startAddress);
            }
            finally
            {
                _semaphore.Release();
            }
        }
        public async Task WriteMultipleRegistersAsync(ushort startAddress, ushort[] values, CancellationToken cancellationToken = default) 
        {
            if (_master == null)
            {
                throw new InvalidOperationException("未连接设备");
            }
            await _semaphore.WaitAsync(cancellationToken);

            using var scope = BeginDeviceScope(_currentDevice);
            _logger.LogDebug("开始写多个寄存器 Start={Start} Count={Count} Values={Value}",
                startAddress,
                (ushort)values.Length,
                string.Join(",", values));

            try
            {
                await _master.WriteMultipleRegistersAsync(
                    _currentDevice!.SlaveId,
                    startAddress,
                    values);

                _logger.LogDebug("写入成功 Start={Start} Count={Count}",
                    startAddress, (ushort)values.Length);
            }
            finally
            {
                _semaphore.Release();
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
