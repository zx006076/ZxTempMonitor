using Microsoft.Extensions.Logging;
using NModbus;
using NModbus.Serial;
using System.IO;
using TempMonitor.Helpers;
using TempMonitor.Services.Interface;

namespace TempMonitor.Services
{
    public class ModbusRtuService : IModbusService, IDisposable
    {
        private IModbusMaster? _master;

        private readonly SemaphoreSlim _semaphore = new(1, 1);

        private readonly SerialPortManager _serialPortManager;
        private readonly ILogger<ModbusRtuService> _logger;
        private readonly ILoggerFactory _loggerFactory;
        public ModbusRtuService(SerialPortManager serialPortManager,
            ILogger<ModbusRtuService> logger, ILoggerFactory loggerFactory)
        {
            _serialPortManager = serialPortManager;
            _logger = logger;
            _loggerFactory = loggerFactory;
        }
        public bool IsConnected => _serialPortManager.IsOpen;

        public async Task ConnectAsync(string portName, CancellationToken cancellationToken = default)
        {
            if (_serialPortManager.IsOpen && _serialPortManager.Port.PortName == portName)
            {
                return;
            }

            ThrowIfDisposed();

            cancellationToken.ThrowIfCancellationRequested();

            bool lockTaken = false;

            try
            {
                await _semaphore.WaitAsync(cancellationToken);
                lockTaken = true;

                IModbusMaster? master = null;

                DisconnectInternal();

                try
                {
                    _serialPortManager.Open(portName);

                    var adapter = new SerialPortAdapter(_serialPortManager.Port);

                    //包装器让会让 TimeoutException 变成 发生在用户代码中的异常
                    //Visual Studio 会认为用户代码中出现了 TimeoutException 于是中断调试提示异常
                    //在调试时可以选择注释掉使用包装器的这几行代码
                    //var streamLogger = _loggerFactory.CreateLogger<LoggingStreamResource>();
                    //var loggingAdapter = new LoggingStreamResource(adapter, streamLogger);

                    var factory = new ModbusFactory();

                    //master = factory.CreateRtuMaster(loggingAdapter);
                    master = factory.CreateRtuMaster(adapter);

                    master.Transport.ReadTimeout = _serialPortManager.Port.ReadTimeout;
                    master.Transport.WriteTimeout = _serialPortManager.Port.WriteTimeout;
                    master.Transport.Retries = 0;
                    master.Transport.WaitToRetryMilliseconds = 0;

                    _master = master;
                }
                catch (Exception ex)
                {
                    master?.Dispose();
                    _serialPortManager.Close();
                    _logger.LogError(ex, "Modbus RTU 初始化失败 {PortName}", portName);
                    throw;
                }
            }
            finally
            {
                if (lockTaken)
                {
                    _semaphore.Release();
                }
            }

        }
        public async Task DisconnectAsync(CancellationToken cancellationToken = default)
        {
            ThrowIfDisposed();
            bool lockTaken = false;

            try
            {
                await _semaphore.WaitAsync(cancellationToken);

                lockTaken = true;
                DisconnectInternal();
            }
            finally
            {
                if (lockTaken)
                {
                    _semaphore.Release();
                }
            }
        }
        private void DisconnectInternal()
        {
            _master?.Dispose();
            _master = null;

            if (_serialPortManager.IsOpen)
            {
                _serialPortManager.Close();
            }
        }

        private bool _disposed;
        private void ThrowIfDisposed()
        {
            ObjectDisposedException.ThrowIf(_disposed, this);
        }
        public void Dispose()
        {
            if (_disposed)
            {
                return;
            }

            _disposed = true;

            DisconnectInternal();

            _semaphore.Dispose();
        }

        public async Task<float> ReadFloatAsync(byte slaveId, ushort startAddress, CancellationToken cancellationToken = default)
        {
            ushort[] registers = await ReadHoldingRegistersAsync(
                slaveId,
                startAddress,
                2,
                cancellationToken);

            byte[] bytes = [
                (byte)(registers[0] >> 8),
                (byte)(registers[0] & 0xFF),

                (byte)(registers[1] >> 8),
                (byte)(registers[1] & 0xFF)];

            if (BitConverter.IsLittleEndian)
            {
                Array.Reverse(bytes);
            }
            float value = BitConverter.ToSingle(bytes, 0);

            _logger.LogDebug("读取浮点数 SlaveId={SlaveId} Address={Address} Value={Value}",
                slaveId,
                startAddress,
                value);

            return value;
        }
        public async Task WriteFloatAsync(byte slaveId, ushort startAddress, float value, CancellationToken cancellationToken = default)
        {
            byte[] bytes = BitConverter.GetBytes(value);

            if (BitConverter.IsLittleEndian)
            {
                Array.Reverse(bytes);
            }

            ushort[] registers = [
                (ushort)(bytes[0] << 8 | bytes[1]),
                (ushort)(bytes[2] << 8 | bytes[3])];

            await WriteMultipleRegistersAsync(
                slaveId,
                startAddress,
                registers,
                cancellationToken);

            _logger.LogDebug("写入浮点数 SlaveId={SlaveId} Start={Start} Value={Value}",
                slaveId,
                startAddress, value);
        }

        public async Task<ushort[]> ReadHoldingRegistersAsync(byte slaveId, ushort startAddress, ushort numberOfPoints, CancellationToken cancellationToken = default)
        {
            _logger.LogDebug("开始读取保持寄存器 SlaveId={SlaveId} Start={Start} Count={Count}",
                    slaveId,
                    startAddress,
                    numberOfPoints);

            var results = await ExecuteAsync(
                master => master.ReadHoldingRegistersAsync(
                    slaveId,
                    startAddress,
                    numberOfPoints),
                cancellationToken);

            _logger.LogDebug("读取成功 SlaveId={SlaveId} Values={Values}",
                slaveId,
                string.Join(",", results));

            return results;
        }
        public async Task WriteSingleRegisterAsync(byte slaveId, ushort startAddress, ushort value, CancellationToken cancellationToken = default)
        {
            _logger.LogDebug("开始写单个寄存器 SlaveId={SlaveId} Start={Start} Value={Value}",
                slaveId,
                startAddress,
                value);

            await ExecuteAsync(
                master => master.WriteSingleRegisterAsync(
                    slaveId,
                    startAddress,
                    value));

            _logger.LogDebug("写入成功 SlaveId={SlaveId} Start={Start}",
                slaveId,
                startAddress);
        }
        public async Task WriteMultipleRegistersAsync(byte slaveId, ushort startAddress, ushort[] values, CancellationToken cancellationToken = default)
        {
            _logger.LogDebug("开始写多个寄存器 SlaveId={SlaveId} Start={Start} Count={Count} Values={Value}",
                slaveId,
                startAddress,
                (ushort)values.Length,
                string.Join(",", values));

            await ExecuteAsync(master => master.WriteMultipleRegistersAsync(
                slaveId,
                startAddress,
                values));

            _logger.LogDebug("写入成功 SlaveId={SlaveId} Start={Start} Count={Count}",
                slaveId,
                startAddress,
                (ushort)values.Length);
        }
        private async Task<T> ExecuteAsync<T>(Func<IModbusMaster, Task<T>> action,
            CancellationToken cancellationToken = default)
        {
            ThrowIfDisposed();

            await _semaphore.WaitAsync(cancellationToken);

            try
            {
                if (_master == null || !_serialPortManager.IsOpen)
                {
                    throw new InvalidOperationException("未连接 Modbus 设备");
                }

                return await action(_master);
            }
            catch (TimeoutException ex)
            {
                _logger.LogWarning("Modbus通信超时: {Message}", ex.Message);

                throw;
            }
            catch (IOException ex)
            {
                _logger.LogWarning("串口通信异常: {Message}", ex.Message);

                throw;
            }
            catch (SlaveException ex)
            {
                _logger.LogWarning(
                    "从站返回异常码 Function={FunctionCode} Code={ExceptionCode}",
                    ex.FunctionCode,
                    ex.SlaveExceptionCode);

                throw;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Modbus通信失败");

                throw;
            }
            finally
            {
                _semaphore.Release();
            }
        }
        private async Task ExecuteAsync(Func<IModbusMaster, Task> action,
            CancellationToken cancellationToken = default)
        {
            ThrowIfDisposed();

            await _semaphore.WaitAsync(cancellationToken);

            try
            {
                if (_master == null || !_serialPortManager.IsOpen)
                {
                    throw new InvalidOperationException("未连接 Modbus 设备");
                }

                await action(_master);
            }
            finally
            {
                _semaphore.Release();
            }
        }
    }
}
