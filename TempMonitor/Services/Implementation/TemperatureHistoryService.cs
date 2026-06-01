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
        private readonly IRepository _repository;
        private readonly ILogger<TemperatureHistoryService> _logger;

        public TemperatureHistoryService(IRepository repository, ILogger<TemperatureHistoryService> logger)
        {
            _repository = repository;
            _logger = logger;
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

        public async Task SaveRecordsAsync(IEnumerable<TemperatureRecord> records, CancellationToken token)
        {
            await _repository.AddRecordsAsync(
                records.ToList(),
                token);
        }
    }
}
