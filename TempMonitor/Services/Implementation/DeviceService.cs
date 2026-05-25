using NModbus;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TempMonitor.Data.Entities;
using TempMonitor.Services.Interface;
using TempMonitor.Services.Runtime;

namespace TempMonitor.Services.Implementation
{
    public class DeviceService
    {
        private readonly List<DeviceRuntime> _devices = new();
        public IReadOnlyList<DeviceRuntime> Devices => _devices;

        private CancellationTokenSource? _cts;

        private readonly IRepository _repository;
        private readonly IModbusService _modbusService;
        public DeviceService(IRepository repository, IModbusService modbusRtuService)
        {
            _repository = repository;
            _modbusService = modbusRtuService;
        }
        public async Task InitializeAsync()
        {
            var devices = await _repository.GetDevicesAsync();

            foreach (var device in devices)
            {
                _devices.Add(new DeviceRuntime
                {
                    DeviceId = device.Id
                });
            }
        }
        public void Start()
        {
            _cts = new CancellationTokenSource();

            Task.Run(() => WorkerLoop(_cts.Token));
        }
        private async Task WorkerLoop(CancellationToken token)
        {
            while (!token.IsCancellationRequested)
            {
            }
            await Task.Delay(1000, token);
        }
    }
}
