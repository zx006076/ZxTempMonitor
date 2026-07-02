using Microsoft.Extensions.Logging;
using NModbus;
using System.IO;
using System.Net.Sockets;

namespace TempMonitor.Services
{
    public class ModbusTcpService : IDisposable
    {
        private IModbusMaster? _master;

        private readonly SemaphoreSlim _semaphore = new(1, 1);

        private readonly TcpClientManager _tcpClientManager;
        private readonly ILogger<ModbusTcpService> _logger;
        public ModbusTcpService(TcpClientManager tcpClientManager,
            ILogger<ModbusTcpService> logger)
        {
            _tcpClientManager = tcpClientManager;
            _logger = logger;
        }


        /// <summary>
        /// 连接到指定的TCP连接
        /// </summary>
        /// <param name="ip">IP地址</param>
        /// <param name="port">端口号</param>
        public async Task ConnectAsync(string ip, int port, CancellationToken cancellationToken = default) 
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
                    await _tcpClientManager.ConnectAsync(ip, port, cancellationToken);

                    cancellationToken.ThrowIfCancellationRequested();

                    var factory = new ModbusFactory();

                    master = factory.CreateMaster(_tcpClientManager.Client);

                    // 设置超时时间
                    master.Transport.ReadTimeout = 500;
                    master.Transport.WriteTimeout = 500;
                    master.Transport.Retries = 0;
                    master.Transport.WaitToRetryMilliseconds = 0;

                    _master = master;

                    _logger.LogInformation("Modbus TCP 初始化成功 {Ip}:{Port}", ip, port);
                }
                catch (Exception ex)
                {
                    master?.Dispose();
                    _tcpClientManager.Disconnect();
                    _logger.LogError(ex, "Modbus TCP 初始化失败 {Ip}:{Port}", ip, port);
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
        /// 断开当前连接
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

            _tcpClientManager.Disconnect();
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
        public async Task<float> ReadFloatAsync(byte unitId, ushort startAddress, CancellationToken cancellationToken = default)
        {
            ushort[] registers = await ReadHoldingRegistersAsync(
                unitId,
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

            _logger.LogDebug("TCP读取浮点数 UnitId={UnitId} Address={Address} Value={Value}",
                unitId,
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
        public async Task<ushort[]> ReadHoldingRegistersAsync(byte unitId, ushort startAddress, ushort numberOfPoints, CancellationToken cancellationToken = default)
        {
            _logger.LogDebug("TCP开始读取保持寄存器 UnitId={UnitId} Start={Start} Count={Count}",
                    unitId,
                    startAddress,
                    numberOfPoints);

            var results = await ExecuteAsync(
                master => master.ReadHoldingRegistersAsync(
                    unitId,
                    startAddress,
                    numberOfPoints),
                cancellationToken);

            _logger.LogDebug("TCP读取成功 UnitId={UnitId} Values={Values}",
                unitId,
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
                if (_master == null)
                {
                    throw new InvalidOperationException("未连接 Modbus TCP 设备");
                }

                try
                {
                    return await action(_master);
                }
                catch (TimeoutException ex)
                {
                    _logger.LogWarning("Modbus TCP通信超时: {Message}", ex.Message);

                    throw;
                }
                catch (SocketException ex)
                {
                    // 连接已断开，需要重新连接
                    _logger.LogWarning("TCP连接已断开，错误码: {ErrorCode}", ex.SocketErrorCode);
                    DisconnectInternal(); // 清理无效连接
                    throw;
                }
                catch (IOException ex)
                {
                    // 网络流异常，通常也是连接问题
                    _logger.LogWarning("网络流异常: {Message}", ex.Message);
                    DisconnectInternal(); // 清理无效连接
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
                    _logger.LogError(ex, "Modbus TCP通信失败");

                    throw;
                }
            }
            finally
            {
                _semaphore.Release();
            }
        }
    }
}
