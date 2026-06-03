using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TempMonitor.Data.Entities;
using TempMonitor.Services.Interface;
using TempMonitor.Services.Runtime;

namespace TempMonitor.Services
{
    public class TemperatureHistoryService
    {
        private readonly IRepository _repository;
        private readonly ILogger<TemperatureHistoryService> _logger;

        public TemperatureHistoryService(IRepository repository, ILogger<TemperatureHistoryService> logger)
        {
            _repository = repository;
            _logger = logger;
        }
        public async Task CheckHistoryRecordAsync(DeviceRuntime runtime, CancellationToken token)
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

            await SaveRecordAsync(
                runtime.DeviceId,
                runtime.Temperature,
                token);

            runtime.LastChangeRecordTemperature = runtime.Temperature;
        }
        public async Task CheckSnapshotAsync(DeviceRuntime runtime, DateTime now, CancellationToken token)
        {
            if (runtime.LastSnapshotTime is null)
            {
                await SaveRecordAsync(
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

            await SaveRecordAsync(
                runtime.DeviceId,
                runtime.Temperature,
                token);

            runtime.LastSnapshotTime = now;
        }
        public async Task SaveRecordAsync(int deviceId, float temperature, CancellationToken token)
        {
            await _repository.AddRecordAsync(
                new TemperatureRecord
                {
                    DeviceId = deviceId,
                    Temperature = temperature,
                    Timestamp = DateTime.Now
                }
            , token);
        }
    }
}
