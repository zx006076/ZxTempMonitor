using Microsoft.Extensions.Logging;
using NModbus;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TempMonitor.Data.Entities;
using TempMonitor.Data.Entities.Enums;
using TempMonitor.Services.Interface;
using TempMonitor.Services.Runtime;

namespace TempMonitor.Services.Implementation
{
    public class DeviceService : IDisposable
    {
        private readonly List<DeviceRuntime> _devices = new();
        public IReadOnlyList<DeviceRuntime> Devices => _devices;

        private CancellationTokenSource? _cts;
        private Task? _workerTask;

        private readonly ILogger<DeviceService> _logger;
        private readonly IRepository _repository;
        private readonly IModbusService _modbusService;
        public DeviceService(ILogger<DeviceService> logger,IRepository repository, IModbusService modbusRtuService)
        {
            _logger = logger;
            _repository = repository;
            _modbusService = modbusRtuService;
        }
        public async Task InitializeAsync()
        {
            _devices.Clear();

            var devices = await _repository.GetDevicesAsync();

            foreach (var device in devices)
            {
                _devices.Add(new DeviceRuntime
                {
                    DeviceId = device.Id,
                    DeviceName = device.DeviceName,
                    PortName = device.PortName,
                    SlaveId = device.SlaveId,
                    Points = device.ModbusPoints.ToList()
                });
            }
        }
        public async Task Start()
        {
            if (_cts != null)
            {
                return;
            }

            _cts = new CancellationTokenSource();

            var firstDevice = _devices.FirstOrDefault();
            if (firstDevice is null)
            {
                return;
            }

            await _modbusService.ConnectAsync(firstDevice.PortName);

            _workerTask = Task.Run(() => WorkerLoop(_cts.Token));
        }
        public async Task StopAsync()
        {
            if (_cts == null)
            {
                return;
            }

            _cts.Cancel();

            if (_workerTask != null)
            {
                await _workerTask;
            }

            await _modbusService.DisconnectAsync();

            _cts.Dispose();

            _cts = null;
            _workerTask = null;
        }
        public async Task ReloadAsync()
        {
            await StopAsync();

            await InitializeAsync();

            await Start();
        }
        private async Task WorkerLoop(CancellationToken token)
        {
            while (!token.IsCancellationRequested)
            {
                foreach (var device in _devices)
                {
                    try
                    {
                        var points = device.Points.Where(p => p.IsEnabled).ToList();

                        var point = points.FirstOrDefault(
                                p => p.RegisterType == ModbusRegisterType.HoldingRegister
                                && p.DataType == ModbusDataType.Float);

                        if(point != null) 
                        {
                            float value = await _modbusService.ReadFloatAsync(
                                device.SlaveId,
                                point.Address,
                                token);

                            device.Temperature = value;
                            device.IsOnline = true;
                            device.LastUpdateTime = DateTime.Now;
                        }                     
                    }
                    catch (OperationCanceledException)
                    {
                        break;
                    }
                    catch (Exception ex)
                    {
                        device.IsOnline = false;

                        _logger.LogError(ex, "设备采集失败 Device={DeviceName}", device.DeviceName);
                    }
                }
                try
                {
                    await Task.Delay(500, token);
                }
                catch (OperationCanceledException)
                {
                    break;
                }
            }
        }
        private bool _disposed;
        public void Dispose()
        {
            if (_disposed)
            {
                return;
            }

            _disposed = true;

            try
            {
                StopAsync().GetAwaiter().GetResult();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "停止 DeviceService 失败");
            }

            _cts?.Dispose();
        }
    }
}
