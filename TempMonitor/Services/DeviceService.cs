using Microsoft.Extensions.Logging;
using TempMonitor.Data.Entities.Enums;
using TempMonitor.Services.Interface;
using TempMonitor.Services.Runtime;

namespace TempMonitor.Services
{
    public class DeviceService
    {
        private readonly List<DeviceRuntime> _devices = new();
        public IReadOnlyList<DeviceRuntime> Devices => _devices;

        private CancellationTokenSource? _cts;
        private Task? _workerTask;


        private readonly ILogger<DeviceService> _logger;
        private readonly IRepository _repository;
        private readonly ModbusRtuService _modbusRtuService;
        private readonly TemperatureHistoryService _historyService;
        private readonly AlarmService _alarmService;
        public DeviceService(ILogger<DeviceService> logger, IRepository repository,
            ModbusRtuService modbusRtuService,TemperatureHistoryService historyService
            , AlarmService alarmService)
        {
            _logger = logger;
            _repository = repository;
            _modbusRtuService = modbusRtuService;
            _historyService = historyService;
            _alarmService = alarmService;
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
                    ConsecutiveFailures = 0,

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

            await _modbusRtuService.ConnectAsync(firstDevice.PortName);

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

                await _modbusRtuService.DisconnectAsync();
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
                    if (!device.IsOnline && device.NextRetryTime.HasValue)
                    {
                        if (DateTime.Now < device.NextRetryTime)
                        {
                            continue;
                        }
                    }

                    try
                    {
                        var points = device.Points.Where(p => p.IsEnabled).ToList();

                        var point = points.FirstOrDefault(
                                p => p.RegisterType == ModbusRegisterType.HoldingRegister
                                && p.DataType == ModbusDataType.Float);

                        if (point != null)
                        {
                            float value = await _modbusRtuService.ReadFloatAsync(
                                device.SlaveId,
                                point.Address,
                                token);

                            var now = DateTime.Now;

                            bool recovered = !device.IsOnline && 
                                device.LastFailureTime.HasValue;

                            if (recovered)
                            {
                                var offlineDuration = now - device.LastFailureTime!.Value;

                                _logger.LogInformation(
                                    "设备恢复在线 SlaveId={SlaveId} Device={DeviceName} OfflineSeconds={OfflineSeconds}",
                                    device.SlaveId,
                                    device.DeviceName,
                                    offlineDuration.TotalSeconds);

                                device.LastFailureTime = null;
                            }

                            device.IsOnline = true;
                            device.Temperature = value;
                            device.ConsecutiveFailures = 0;
                            device.LastSuccessTime = now;
                            device.NextRetryTime = null;

                            await _alarmService.CheckAlarmAsync(device, token);

                            //await _historyService.CheckHistoryRecordAsync(device, token);
                            //await _historyService.CheckSnapshotAsync(device, now, token);
                        }                     
                    }
                    catch (OperationCanceledException)
                    {
                        break;
                    }
                    catch (Exception ex)
                    {
                        device.ConsecutiveFailures++;

                        var now = DateTime.Now;

                        if (device.ConsecutiveFailures == 3)
                        {
                            device.IsOnline = false;
                            device.LastFailureTime = now;

                            device.IsHighTemperatureAlarm = false;
                            device.IsLowTemperatureAlarm = false;

                            _logger.LogWarning("设备采集失败 SlaveId={SlaveId} Device={DeviceName} Error={Error}",
                                device.SlaveId,
                                device.DeviceName,
                                ex.Message);
                        }

                        if (device.ConsecutiveFailures >= 3)
                        {
                            device.NextRetryTime = now.AddSeconds(GetRetrySeconds(device.ConsecutiveFailures));
                        }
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

        private static int GetRetrySeconds(int failures)
        {
            return failures switch
            {
                3 => 5,
                4 => 10,
                5 => 20,
                _ => 30
            };
        }
    }
}
