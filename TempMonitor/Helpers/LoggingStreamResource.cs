using Microsoft.Extensions.Logging;
using NModbus.IO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TempMonitor.Services.Implementation;

namespace TempMonitor.Helpers
{
    public class LoggingStreamResource : IStreamResource
    {
        private readonly IStreamResource _inner;

        private readonly ILogger<LoggingStreamResource> _logger;

        public LoggingStreamResource(IStreamResource inner, ILogger<LoggingStreamResource> logger)
        {
            _inner = inner;
            _logger = logger;
        }

        public int ReadTimeout
        {
            get => _inner.ReadTimeout;
            set => _inner.ReadTimeout = value;
        }

        public int WriteTimeout
        {
            get => _inner.WriteTimeout;
            set => _inner.WriteTimeout = value;
        }

        public int InfiniteTimeout => _inner.InfiniteTimeout;

        public void DiscardInBuffer()
        {
            _inner.DiscardInBuffer();
        }

        public void Dispose()
        {
            _inner.Dispose();
        }

        public int Read(byte[] buffer, int offset, int count)
        {
            try
            {
                int read = _inner.Read(buffer, offset, count);

                if (read > 0)
                {
                    string hex = BitConverter.ToString(
                        buffer,
                        offset,
                        read);

                    _logger.LogTrace(
                        "RX: {Hex}",
                        hex);
                }

                return read;
            }
            catch (TimeoutException ex)
            {
                _logger.LogDebug(
                    ex,
                    "串口读取超时 Offset={Offset} Count={Count}",
                    offset,
                    count);

                throw;
            }
        }

        public void Write(byte[] buffer, int offset, int count)
        {
            try
            {
                string hex = BitConverter.ToString(
                    buffer,
                    offset,
                    count);

                _logger.LogTrace(
                    "TX: {Hex}",
                    hex);

                _inner.Write(buffer, offset, count);
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "串口写入失败");

                throw;
            }
        }
    }
}
