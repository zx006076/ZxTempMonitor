using Microsoft.Extensions.Logging;
using System.Net.Sockets;

namespace TempMonitor.Services
{
    public class TcpClientManager : IDisposable
    {
        private TcpClient? _tcpClient;

        public TcpClient Client => _tcpClient ?? throw new InvalidOperationException("TCP连接未建立");

        private readonly ILogger<TcpClientManager> _logger;

        public TcpClientManager(ILogger<TcpClientManager> logger)
        {
            _logger = logger;
        }

        public async Task ConnectAsync(string ip, int port, CancellationToken cancellationToken = default)
        {
            Disconnect();

            _tcpClient = new TcpClient();

            _logger.LogInformation("开始建立TCP连接 {Ip} {Port}",
                ip,
                port);

            try
            {
                await _tcpClient.ConnectAsync(ip, port, cancellationToken);

                _logger.LogInformation("TCP连接建立成功 {Ip} {Port}",
                    ip,
                    port);
            }
            catch (Exception ex)
            {
                _tcpClient?.Dispose();
                _tcpClient = null;
                _logger.LogError(ex, "TCP连接建立失败 {Ip} {Port}",
                    ip,
                    port);
                throw;
            }
        }
        public void Disconnect()
        {
            if (_tcpClient == null) 
            {
                return;
            }

            _tcpClient.Dispose();
            _tcpClient = null;
        }

        public void Dispose()
        {
            Disconnect();
        }
    }
}
