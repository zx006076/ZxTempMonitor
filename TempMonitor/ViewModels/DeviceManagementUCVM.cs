using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using TempMonitor.Data.Entities;
using TempMonitor.Data.Entities.Enums;
using TempMonitor.Helpers;
using TempMonitor.Services.Interface;
using TempMonitor.Views;

namespace TempMonitor.ViewModels
{
    public partial class DeviceManagementUCVM : ViewModelBase
    {
        private readonly IRepository _repository;
        public DeviceManagementUCVM(IRepository repository)
        {
            _repository = repository;
        }
        public ObservableCollection<Device> Devices { get; } = new();

        [ObservableProperty]
        [NotifyCanExecuteChangedFor(nameof(DeleteDeviceCommand))]
        [NotifyCanExecuteChangedFor(nameof(EditDeviceCommand))]
        [NotifyCanExecuteChangedFor(nameof(AddPointCommand))]
        [NotifyCanExecuteChangedFor(nameof(EditPointCommand))]
        [NotifyCanExecuteChangedFor(nameof(DeletePointCommand))]
        private Device? selectedDevice;

        public ObservableCollection<ModbusPoint> Points { get; } = new();

        [ObservableProperty]
        [NotifyCanExecuteChangedFor(nameof(EditPointCommand))]
        [NotifyCanExecuteChangedFor(nameof(DeletePointCommand))]
        private ModbusPoint? selectedPoint;

        [RelayCommand]
        public async Task AddDeviceAsync() 
        {
            DeviceEditVM vm = new();

            DeviceEditWindow window = new() 
            {
                DataContext = vm,
                Owner = App.Current.MainWindow,
            };

            bool? result = window.ShowDialog();

            if (result != true)
            {
                return;
            }
            if (vm.SelectedPortName == null)
            {
                MessageBox.Show("请选择COM口");
                return;
            }

            Device device = new()
            {
                DeviceName = vm.DeviceName,
                PortName = vm.SelectedPortName,
                SlaveId = vm.SlaveId,
            };
            await _repository.AddDeviceAsync(device);

            Devices.Add(device);
        }

        [RelayCommand(CanExecute = nameof(HasSelectedDevice))]
        public async Task EditDeviceAsync() 
        {
            var device = SelectedDevice;

            DeviceEditVM vm = new() 
            {
                DeviceName = device.DeviceName,
                SelectedPortName = device.PortName,
                SlaveId = device.SlaveId,
            };

            DeviceEditWindow window = new()
            {
                DataContext = vm,
                Owner = App.Current.MainWindow,
            };
            bool? result = window.ShowDialog();

            if (result != true)
            {
                return;
            }

            device.DeviceName = vm.DeviceName;
            device.PortName = vm.SelectedPortName!;
            device.SlaveId = vm.SlaveId;

            await _repository.UpdateDeviceAsync(device);
        }

        [RelayCommand(CanExecute = nameof(HasSelectedDevice))]
        public async Task DeleteDeviceAsync()
        {
            var device = SelectedDevice;

            bool confirm = MessageBox.Show($"确定删除设备 {device.DeviceName} 吗？", "确认删除",
                MessageBoxButton.YesNo, MessageBoxImage.Warning) == MessageBoxResult.Yes;

            if (!confirm)
            {
                return;
            }

            try
            {
                await _repository.DeleteDeviceAsync(device.Id);

                Devices.Remove(device);
            }
            catch (DbUpdateException)
            {
                MessageBox.Show(
                    "该设备下存在点位配置，请先删除所有点位后再删除设备。",
                    "删除失败",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning);
            }
        }

        private bool HasSelectedDevice() => SelectedDevice != null;

        private bool HasSelectedDeviceAndPoint() 
        {
            return SelectedDevice != null && SelectedPoint != null;
        }
        partial void OnSelectedDeviceChanged(Device? value) 
        {
            SelectedPoint = null;

            _ = LoadPointsAsync(value);
        }


        [RelayCommand(CanExecute = nameof(HasSelectedDevice))]
        public async Task AddPointAsync() 
        {
            PointEditVM vm = new();

            PointEditWindow window = new()
            {
                DataContext = vm,
                Owner = App.Current.MainWindow,
            };

            bool? result = window.ShowDialog();

            if (result != true)
            {
                return;
            }

            ModbusPoint point = new()
            {
                DeviceId = SelectedDevice.Id,

                PointName = vm.PointName,
                Address = vm.Address,
                RegisterType = vm.RegisterType,
                DataType = vm.DataType,
                IsEnabled = vm.IsEnabled,
                Unit = vm.Unit,
            };
            await _repository.AddPointAsync(point);

            Points.Add(point);
        }

        [RelayCommand(CanExecute = nameof(HasSelectedDeviceAndPoint))]
        public async Task EditPointAsync() 
        {
            var point = SelectedPoint;

            PointEditVM vm = new()
            {
                PointName = point.PointName,
                Address = point.Address,
                RegisterType = point.RegisterType,
                DataType = point.DataType,
                IsEnabled = point.IsEnabled,
                Unit = point.Unit,
            };

            PointEditWindow window = new()
            {
                DataContext = vm,
                Owner = App.Current.MainWindow,
            };

            bool? result = window.ShowDialog();

            if (result != true)
            {
                return;
            }

            point.PointName = vm.PointName;
            point.Address = vm.Address;
            point.RegisterType = vm.RegisterType;
            point.DataType = vm.DataType;
            point.IsEnabled = vm.IsEnabled;
            point.Unit = vm.Unit;

            await _repository.UpdatePointAsync(point);
        }

        [RelayCommand(CanExecute = nameof(HasSelectedDeviceAndPoint))]
        public async Task DeletePointAsync() 
        {
            var device = SelectedDevice;
            var point = SelectedPoint;

            bool confirm = MessageBox.Show($"确定删除 {device.DeviceName} 设备的 {point.PointName} 点位吗？", "确认删除",
                MessageBoxButton.YesNo, MessageBoxImage.Warning) == MessageBoxResult.Yes;

            if (!confirm)
            {
                return;
            }

            await _repository.DeletePointAsync(point.Id);

            Points.Remove(point);
        }

        private async Task LoadPointsAsync(Device? device)
        {
            Points.Clear();

            if (device == null)
            {
                return;
            }

            var points = await _repository
                .GetPointsByDeviceIdAsync(device.Id);

            foreach (var point in points)
            {
                Points.Add(point);
            }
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
