using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TempMonitor.Data.Entities;
using TempMonitor.Services.Interface;

namespace TempMonitor.Services.Implementation
{
    public class TemperatureHistoryService
    {
        private CancellationTokenSource? _cts;
        private Task? _task;

        private readonly DeviceService _deviceService;
        private readonly IRepository _repository;
        private readonly ILogger<TemperatureHistoryService> _logger;

        public TemperatureHistoryService(DeviceService deviceService, IRepository repository, ILogger<TemperatureHistoryService> logger)
        {
            _deviceService = deviceService;
            _repository = repository;
            _logger = logger;
        }
        public Task StartAsync()
        {
            if (_cts != null)
            {
                return Task.CompletedTask;
            }

            _cts = new CancellationTokenSource();

            _task = Task.Run(() => ExecuteAsync(_cts.Token));

            return Task.CompletedTask;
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

                if (_task != null)
                {
                    await _task;
                }
            }
            finally
            {
                _cts.Dispose();

                _cts = null;
                _task = null;
            }
        }
        public async Task ExecuteAsync(CancellationToken cancellationToken)
        {
            while (!cancellationToken.IsCancellationRequested)
            {
                try
                {
                    await SaveSnapshotAsync(cancellationToken);
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex,
                        "保存温度历史记录失败");
                }

                try
                {
                    await Task.Delay(TimeSpan.FromSeconds(30), cancellationToken);
                }
                catch (OperationCanceledException)
                {
                    break;
                }
            }
        }
        private async Task SaveSnapshotAsync(CancellationToken cancellationToken)
        {
            var devices = _deviceService.Devices.ToList();

            if (devices.Count == 0)
                return;

            var histories = devices.
                Where(x => x.IsOnline)
                .Select(x => new TemperatureRecord
                {
                    DeviceId = x.DeviceId,
                    Temperature = x.Temperature,
                    Timestamp = DateTime.Now
                })
            .ToList();

            await _repository.AddRecordsAsync(histories, cancellationToken);
        }
    }
}
