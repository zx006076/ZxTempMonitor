using Microsoft.Extensions.Logging;
using NModbus;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using TempMonitor.Data.Entities;
using TempMonitor.Data.Entities.Enums;
using TempMonitor.Services.Interface;
using TempMonitor.Services.Runtime;

namespace TempMonitor.Services.Implementation
{
    public class DeviceService
    {
        private readonly List<DeviceRuntime> _devices = new();
        public IReadOnlyList<DeviceRuntime> Devices => _devices;

        private CancellationTokenSource? _cts;
        private Task? _workerTask;


        private readonly ILogger<DeviceService> _logger;
        private readonly IRepository _repository;
        private readonly IModbusService _modbusService;
        private readonly TemperatureHistoryService _historyService;
        public DeviceService(ILogger<DeviceService> logger, IRepository repository, 
            IModbusService modbusRtuService,TemperatureHistoryService historyService)
        {
            _logger = logger;
            _repository = repository;
            _modbusService = modbusRtuService;
            _historyService = historyService;
        }
        public async Task InitializeAsync()
        {
            _devices.Clear();

            var devices = await _repository.GetDevicesAsync();


            foreach (var device in devices)
            {
                var tempPoint = device.ModbusPoints.FirstOrDefault(
                    p => p.RegisterType == ModbusRegisterType.HoldingRegister
                    && p.DataType == ModbusDataType.Float);

                _devices.Add(new DeviceRuntime
                {
                    DeviceId = device.Id,
                    DeviceName = device.DeviceName,
                    PortName = device.PortName,
                    SlaveId = device.SlaveId,
                    Points = device.ModbusPoints.ToList(),

                    TemperatureUnit = tempPoint?.Unit ?? ""
                });
            }
        }
        public async Task StartAsync()
        {
            if (_cts != null)
            {
                return;
            }

            var firstDevice = _devices.FirstOrDefault();

            if (firstDevice is null)
            {
                return;
            }

            _cts = new CancellationTokenSource();

            await _modbusService.ConnectAsync(firstDevice.PortName);

            _workerTask = Task.Run(() => WorkerLoop(_cts.Token));
        }
        public async Task StopAsync()
        {
            if (_cts == null)
            {
                return;
            }

            try
            {
                _cts.Cancel();

                if (_workerTask != null)
                {
                    await _workerTask;
                }

                await _modbusService.DisconnectAsync();
            }
            finally 
            {
                _cts.Dispose();
                _cts = null;
                _workerTask = null;
            }

        }
        public async Task ReloadAsync()
        {
            await StopAsync();

            await InitializeAsync();

            await StartAsync();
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

                        if (point != null)
                        {
                            float value = await _modbusService.ReadFloatAsync(
                                device.SlaveId,
                                point.Address,
                                token);

                            var now = DateTime.Now;

                            device.Temperature = value;
                            device.IsOnline = true;
                            device.LastUpdateTime = now;

                            await CheckHistoryRecordAsync(device, token);
                            await CheckSnapshotAsync(device, now, token);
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
                    await Task.Delay(1000, token);
                }
                catch (OperationCanceledException)
                {
                    break;
                }
            }
        }
        private async Task CheckHistoryRecordAsync(DeviceRuntime runtime, CancellationToken token)
        {
            if (runtime.LastChangeRecordTemperature is null)
            {
                runtime.LastChangeRecordTemperature = runtime.Temperature;
                return;
            }

            if (Math.Abs(runtime.Temperature - runtime.LastChangeRecordTemperature.Value) < 0.5f)
            {
                return;
            }

            await _historyService.SaveRecordAsync(
                runtime.DeviceId,
                runtime.Temperature,
                token);

            runtime.LastChangeRecordTemperature = runtime.Temperature;
        }
        private async Task CheckSnapshotAsync(DeviceRuntime runtime, DateTime now, CancellationToken token)
        {
            if (runtime.LastSnapshotTime is null)
            {
                await _historyService.SaveRecordAsync(
                    runtime.DeviceId,
                    runtime.Temperature,
                    token);
                runtime.LastSnapshotTime = now;
                return;
            }

            if (now - runtime.LastSnapshotTime < TimeSpan.FromSeconds(30))
            {
                return;
            }

            await _historyService.SaveRecordAsync(
                runtime.DeviceId,
                runtime.Temperature,
                token);

            runtime.LastSnapshotTime = now;
        }
    }
}
