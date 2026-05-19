using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Serilog.Core;
using System;
using System.Collections.Generic;
using System.IO.Ports;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TempMonitor.Data.Entities;

namespace TempMonitor.Services.Implementation
{
    public class SerialPortManager : IDisposable
    {
        private SerialPort? _serialPort;
        public SerialPort Port => _serialPort ?? throw new InvalidOperationException("串口未打开");
        public bool IsOpen => _serialPort?.IsOpen == true;

        private readonly IConfiguration _configuration;
        private readonly ILogger<SerialPortManager> _logger;
        public SerialPortManager(IConfiguration configuration,ILogger<SerialPortManager> logger )
        {
            _configuration = configuration;
            _logger = logger;
        }
        public void Open(Device device) 
        {
            ArgumentNullException.ThrowIfNull(device);

            Close();

            _logger.LogInformation("开始打开串口 {PortName}", device.PortName);

            try
            {
                _serialPort = new SerialPort
                {
                    PortName = device.PortName,
                    BaudRate = _configuration.GetValue<int>("SerialPorts:BaudRate", 9600),
                    Parity = _configuration.GetValue<Parity>("SerialPorts:Parity", Parity.None),
                    DataBits = _configuration.GetValue<int>("SerialPorts:DataBits", 8),
                    StopBits = _configuration.GetValue<StopBits>("SerialPorts:StopBits", StopBits.One),
                    ReadTimeout = _configuration.GetValue<int>("SerialPorts:ReadTimeout", 500),
                    WriteTimeout = _configuration.GetValue<int>("SerialPorts:WriteTimeout", 500)
                };
                _serialPort.Open();

                _logger.LogDebug("串口配置：{PortName} 波特率={BaudRate} 校验位={Parity} 数据位={DataBits} 停止位={StopBits}",
                    _serialPort.PortName,
                    _serialPort.BaudRate,
                    _serialPort.Parity,
                    _serialPort.DataBits,
                    _serialPort.StopBits);

                _logger.LogInformation("打开串口成功 {PortName}", device.PortName);
            }
            catch (Exception ex)
            {
                _serialPort?.Dispose();
                _serialPort = null;
                _logger.LogError(ex, "打开串口异常 {PortName}", device.PortName);
                throw;
            }
        }
        public void Close()
        {
            if (_serialPort == null) 
            {
                return;
            }

            try 
            {
                if (_serialPort.IsOpen)
                {
                    _serialPort.Close();
                    _logger.LogInformation("串口已关闭 {PortName}", _serialPort.PortName);
                }
            }
            finally 
            {
                _serialPort.Dispose();
                _serialPort = null;
            }
        }
        public void Dispose()
        {
            Close();
        }
    }
}
