using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using System.Configuration;
using TempMonitor.Data.Entities;
using TempMonitor.Data.Entities.Enums;
using TempMonitor.Services.Interface;
using TempMonitor.Services.Runtime;

namespace TempMonitor.Services
{
    public class AlarmService
    {
        private readonly IRepository _repository;
        private readonly IConfiguration _configuration;
        private readonly ILogger<AlarmService> _logger;
        public AlarmService(IRepository repository, IConfiguration configuration, ILogger<AlarmService> logger)
        {
            _repository = repository;
            _configuration = configuration;
            _logger = logger;
        }

        /// <summary>
        /// 修改设备运行时的报警状态
        /// </summary>
        /// <param name="runtime">设备运行时信息</param>
        public async Task CheckAlarmAsync(DeviceRuntime runtime, CancellationToken token) 
        {
            float highLimit = _configuration.GetValue("AlarmConfig:HighTemperature", 60);
            float lowLimit = _configuration.GetValue("AlarmConfig:LowTemperature", 10);

            if (runtime.Temperature >= highLimit)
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

        /// <summary>
        /// 保存报警记录
        /// </summary>
        /// <param name="deviceId">设备id</param>
        /// <param name="alarmType">报警类型</param>
        /// <param name="temperature">温度值</param>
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
