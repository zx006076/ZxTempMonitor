using Microsoft.Extensions.Logging;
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

        /// <summary>
        /// 记录变化过大的历史温度
        /// </summary>
        /// <param name="runtime">设备运行时信息</param>
        /// <returns></returns>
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

        /// <summary>
        /// 定时记录历史温度快照
        /// </summary>
        /// <param name="runtime">设备运行时信息</param>
        /// <param name="now">当前时间</param>
        /// <returns></returns>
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
