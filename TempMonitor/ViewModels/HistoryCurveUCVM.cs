using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using HandyControl.Controls;
using ScottPlot;
using ScottPlot.WPF;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Reflection.Emit;
using System.Text;
using System.Threading.Tasks;
using TempMonitor.Data.Entities;
using TempMonitor.Helpers;
using TempMonitor.Services;
using TempMonitor.Services.Interface;
using TempMonitor.ViewModels.DTOs;

namespace TempMonitor.ViewModels
{
    public partial class HistoryCurveUCVM : ViewModelBase
    {
        private readonly IRepository _repository;
        public HistoryCurveUCVM(IRepository repository)
        {
            _repository = repository;

            StartTime = DateTime.Today;
            EndTime = DateTime.Now;

            PlotControl.Plot.Title("历史温度曲线");
            PlotControl.Plot.Axes.Title.Label.FontSize = 20;
            PlotControl.Plot.XLabel("时间");
            PlotControl.Plot.YLabel("温度(℃)");

            //解决默认字体可能不支持中文，导致方框乱码
            PlotControl.Plot.Font.Automatic();

            PlotControl.Plot.Axes.DateTimeTicksBottom();

            PlotControl.Plot.Grid.IsVisible = false;
            PlotControl.Plot.Axes.Color(Colors.MediumSlateBlue);
        }
        public ObservableCollection<Device> Devices { get; } = [];

        [ObservableProperty]
        private Device? selectedDevice;

        // 开始时间
        [ObservableProperty]
        private DateTime? startTime;

        // 结束时间
        [ObservableProperty]
        private DateTime? endTime;

        public WpfPlot PlotControl { get; } = new();

        private List<TemperatureHistoryPointDto> _currentHistory = [];

        [RelayCommand]
        private async Task SearchAsync()
        {
            if (StartTime is null)
            {
                Growl.Warning("请选择开始时间");
                return;
            }
            if (EndTime is null)
            {
                Growl.Warning("请选择结束时间");
                return;
            }
            if (StartTime > EndTime)
            {
                Growl.Warning("开始时间不能大于结束时间");
                return;
            }
            if (SelectedDevice == null) 
            {
                Growl.Warning("请选择设备");
                return;
            }

            var temperatureRecords = await _repository.GetRecordsByTimeRangeAsync
                (
                    SelectedDevice.Id,
                    StartTime.Value,
                    EndTime.Value
                );
            _currentHistory.Clear();

            foreach (var record in temperatureRecords)
            {
                _currentHistory.Add(
                    new TemperatureHistoryPointDto
                    {
                        Time = record.Timestamp,
                        Temperature = record.Temperature
                    });
            }

            DrawPlot(_currentHistory);
        }
        private void DrawPlot(IEnumerable<TemperatureHistoryPointDto> historyPoints) 
        {
            PlotControl.Plot.Clear();

            double[] xs = historyPoints.Select(x => x.Time.ToOADate()).ToArray();
            double[] ys = historyPoints.Select(x => x.Temperature).ToArray();

            var scatter = PlotControl.Plot.Add.Scatter(xs, ys);
            scatter.LineWidth = 2;
            scatter.MarkerSize = 6;

            PlotControl.Plot.Axes.AutoScale();

            PlotControl.Refresh();
        }

        public async Task LoadDeviceListAsync()
        {
            Devices.Clear();

            var devices = await _repository.GetDevicesAsync();

            foreach (Device device in devices)
            {
                Devices.Add(device);
            }
        }
    }
}
