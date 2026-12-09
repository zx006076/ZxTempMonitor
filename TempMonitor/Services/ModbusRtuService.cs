using Microsoft.Extensions.Logging;
using NModbus;
using NModbus.Serial;
using System.IO;

namespace TempMonitor.Services
{
    public class ModbusRtuService : IDisposable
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

        /// <summary>
        /// 连接到指定的COM口
        /// </summary>
        /// <param name="portName">串口名称</param>
        public async Task ConnectAsync(string portName, CancellationToken cancellationToken = default)
        {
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

                    _logger.LogInformation("Modbus RTU 初始化成功 {PortName}", portName);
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

        /// <summary>
        /// 断开当前连接。
        /// </summary>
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

        /// <summary>
        /// 读单个保持寄存器并转换为浮点数
        /// </summary>
        /// <param name="slaveId">从站Id</param>
        /// <param name="startAddress">寄存器地址</param>
        /// <returns>浮点数值</returns>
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

            _logger.LogDebug("RTU读取浮点数 SlaveId={SlaveId} Address={Address} Value={Value}",
                slaveId,
                startAddress,
                value);

            return value;
        }

        /// <summary>
        /// 读保持寄存器
        /// </summary>
        /// <param name="slaveId">从站Id</param>
        /// <param name="startAddress">起始地址</param>
        /// <param name="numberOfPoints">取的寄存器数量</param>
        /// <returns>寄存器原始值数组</returns>
        public async Task<ushort[]> ReadHoldingRegistersAsync(byte slaveId, ushort startAddress, ushort numberOfPoints, CancellationToken cancellationToken = default)
        {
            _logger.LogDebug("RTU开始读取保持寄存器 SlaveId={SlaveId} Start={Start} Count={Count}",
                    slaveId,
                    startAddress,
                    numberOfPoints);

            var results = await ExecuteAsync(
                master => master.ReadHoldingRegistersAsync(
                    slaveId,
                    startAddress,
                    numberOfPoints),
                cancellationToken);

            _logger.LogDebug("RTU读取成功 SlaveId={SlaveId} Values={Values}",
                slaveId,
                string.Join(",", results));

            return results;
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
                    throw new InvalidOperationException("未连接 Modbus RTU 设备");
                }

                return await action(_master);
            }
            catch (TimeoutException ex)
            {
                _logger.LogWarning("Modbus RTU通信超时: {Message}", ex.Message);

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
                _logger.LogError(ex, "Modbus RTU通信失败");

                throw;
            }
            finally
            {
                _semaphore.Release();
            }
        }
    }
}
