using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TempMonitor.Data.Entities;
using TempMonitor.Data.Entities.Enums;
using TempMonitor.Services.Interface;
using TempMonitor.Services.Runtime;

namespace TempMonitor.Services
{
    public class AlarmService
    {
        private readonly IRepository _repository;
        private readonly ILogger<AlarmService> _logger;
        public AlarmService(IRepository repository, ILogger<AlarmService> logger)
        {
            _repository = repository;
            _logger = logger;
        }

        public async Task CheckAlarmAsync(DeviceRuntime runtime, CancellationToken token) 
        {
            const float highLimit = 60;
            const float lowLimit = 10;

            if(runtime.Temperature >= highLimit) 
            {
                if (!runtime.IsHighTemperatureAlarm) 
                {
                    await SaveAlarmAsync(
                        runtime.DeviceId,
                        AlarmType.HighTemperature,
                        runtime.Temperature,
                        token);

                    runtime.IsHighTemperatureAlarm = true;
                }
            }
            else 
            {
                runtime.IsHighTemperatureAlarm = false;
            }

            if (runtime.Temperature <= lowLimit)
            {
                if (!runtime.IsLowTemperatureAlarm)
                {
                    await SaveAlarmAsync(
                        runtime.DeviceId,
                        AlarmType.LowTemperature,
                        runtime.Temperature,
                        token);

                    runtime.IsLowTemperatureAlarm = true;
                }
            }
            else
            {
                runtime.IsLowTemperatureAlarm = false;
            }
        }
        public async Task SaveAlarmAsync(int deviceId, AlarmType alarmType, float temperature, CancellationToken token)
        {
            await _repository.AddAlarmRecordAsync(
                new AlarmRecord
                {
                    DeviceId = deviceId,
                    AlarmType = alarmType,
                    Temperature = temperature,
                    AlarmTime = DateTime.Now
                },
            token);
        }
    }
}
