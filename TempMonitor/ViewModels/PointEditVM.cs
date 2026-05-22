using CommunityToolkit.Mvvm.ComponentModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TempMonitor.Data.Entities.Enums;

namespace TempMonitor.ViewModels
{
    public partial class PointEditVM : ObservableObject
    {
        [ObservableProperty]
        private string pointName;

        [ObservableProperty]
        private ushort address;

        [ObservableProperty]
        private ModbusRegisterType registerType;

        [ObservableProperty]
        private ModbusDataType dataType;

        [ObservableProperty]
        private bool isEnabled;

        [ObservableProperty]
        private string? unit;

        public Array RegisterTypes { get; } =
            Enum.GetValues(typeof(ModbusRegisterType));

        public Array DataTypes { get; } =
            Enum.GetValues(typeof(ModbusDataType));
    }
}
