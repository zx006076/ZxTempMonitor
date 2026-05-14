using NModbus;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TempMonitor.Data.Entities;
using TempMonitor.Services.Interface;

namespace TempMonitor.Services.Implementation
{
    public class DeviceService
    {
        private readonly List<Device> _devices = new List<Device>();

        private readonly IRepository _repository;
        private readonly IModbusService _modbusService;
        public DeviceService(IRepository repository, IModbusService modbusService)
        {
            _repository = repository;
            _modbusService = modbusService;
        }
        public int OnlineDeviceCount => _devices.Count(x => x.IsOnline == true);
        public int TotalDeviceCount => _devices.Count;
    }
}
