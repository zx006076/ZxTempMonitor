using TempMonitor.Data.Entities.Enums;

namespace TempMonitor.ViewModels.DTOs
{
    public class AlarmRecordDto
    {
        public string DeviceName { get; set; } = "";

        public string AlarmTypeText
        {
            get 
            {
                return AlarmType switch
                {
                    AlarmType.HighTemperature => "高温报警",
                    AlarmType.LowTemperature => "低温报警",
                    _ => "未知"
                };
            }
        }
        public AlarmType AlarmType { get; set; }
        public string TemperatureText 
        {
            get 
            {
                return $"{Temperature} °C";
            }
        }
        public float Temperature { get; set; }

        public DateTime AlarmTime { get; set; }
    }
}
