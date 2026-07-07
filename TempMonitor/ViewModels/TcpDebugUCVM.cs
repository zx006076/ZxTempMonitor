using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System.IO;
using System.Net;
using System.Net.Sockets;
using System.Text;
using TempMonitor.Helpers;
using TempMonitor.Services;

namespace TempMonitor.ViewModels
{
    public partial class TcpDebugUCVM : ViewModelBase
    {
        private readonly ModbusTcpService _modbusTcpService;
        public TcpDebugUCVM(ModbusTcpService modbusTcpService)
        {
            _modbusTcpService = modbusTcpService;
        }

        [ObservableProperty]
        public string ip = "127.0.0.1";

        [ObservableProperty]
        public int port = 502;

        [ObservableProperty]
        public byte unitId = 1;

        [ObservableProperty]
        public ushort address = 0;

        [ObservableProperty]
        public float? readResult;

        [ObservableProperty]
        public string logText = string.Empty;

        [ObservableProperty]
        [NotifyCanExecuteChangedFor(nameof(ConnectCommand))]
        [NotifyCanExecuteChangedFor(nameof(DisconnectCommand))]
        [NotifyCanExecuteChangedFor(nameof(ReadCommand))]
        private bool isConnected;

        private bool CanExecuteConnect() => !IsConnected;
        private bool CanExecuteDisconnect() => IsConnected;
        private bool CanExecuteRead() => IsConnected;

        [RelayCommand(CanExecute = nameof(CanExecuteConnect))]
        private async Task ConnectAsync() 
        {
            try
            {
                AddLog($"正在连接 {Ip}:{Port}...");
                await _modbusTcpService.ConnectAsync(Ip, Port);
                ReadResult = null;
                IsConnected = true;
                AddLog("连接成功");
            }
            catch (Exception ex)
            {
                IsConnected = false;
                AddLog($"连接失败: {ex.Message}");
            }
        }

        [RelayCommand(CanExecute = nameof(CanExecuteDisconnect))]
        private async Task DisconnectAsync() 
        {
            try
            {
                await _modbusTcpService.DisconnectAsync();
                AddLog("已断开TCP连接");
            }
            catch (Exception ex)
            {
                AddLog($"断开连接异常: {ex.Message}");
            }
            finally 
            {
                IsConnected = false;
                ReadResult = null;
            }
        }

        [RelayCommand(CanExecute = nameof(CanExecuteRead))]
        private async Task ReadAsync() 
        {
            try
            {
                AddLog($"正在读取 UnitId={UnitId}, Address={Address}...");
                var result = await _modbusTcpService.ReadFloatAsync(UnitId, Address);
                ReadResult = result;
                AddLog($"读取成功: {result:F2} °C");
            }
            catch (SocketException ex)
            {
                IsConnected = false;
                AddLog($"TCP连接已断开：{ex.Message}");
            }
            catch (IOException ex) 
            {
                IsConnected = false;
                AddLog($"TCP连接已断开：{ex.Message}");
            }
            catch (Exception ex)
            {
                AddLog($"读取失败: {ex.Message}");
            }
        }

        private readonly StringBuilder _logBuilder = new();
        private void AddLog(string message)
        {
            _logBuilder.AppendLine(
                $"[{DateTime.Now:HH:mm:ss.fff}] {message}");

            LogText = _logBuilder.ToString();
        }

        [RelayCommand]
        private void ClearLog()
        {
            _logBuilder.Clear();

            LogText = string.Empty;
        }
    }
}
