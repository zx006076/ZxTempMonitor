using CommunityToolkit.Mvvm.ComponentModel;
using Microsoft.EntityFrameworkCore.Query;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;
using TempMonitor.Data.Entities.Enums;

namespace TempMonitor.Data.Entities
{
    public class ModbusPoint : ObservableObject
    {
        public int Id { get; set; } 
        /// <summary>
        /// 对应的设备Id
        /// </summary>
        public int DeviceId { get; set; }
        /// <summary>
        /// 用于配置EFCore单向导航属性
        /// </summary>
        public Device? Device { get; set; }

        private string pointName;
        /// <summary>
        /// 点位名称
        /// </summary>        
        public string PointName
        {
            get => pointName;
            set => SetProperty(ref pointName, value);
        }

        private ushort address;
        /// <summary>
        /// PLC地址
        /// </summary>
        public ushort Address
        {
            get => address;
            set => SetProperty(ref address, value);
        }

        private ModbusRegisterType registerType;
        /// <summary>
        /// 寄存器类型
        /// </summary>
        public ModbusRegisterType RegisterType
        {
            get => registerType;
            set => SetProperty(ref registerType, value);
        }

        private ModbusDataType dataType;
        /// <summary>
        /// 数据类型
        /// </summary>
        public ModbusDataType DataType 
        { 
            get => dataType;
            set => SetProperty(ref dataType, value);
        }

        private bool isEnabled;
        /// <summary>
        /// 是否启用
        /// </summary>
        public bool IsEnabled
        {
            get => isEnabled;
            set => SetProperty(ref isEnabled, value);
        }

        private string? unit;
        /// <summary>
        /// 数据单位（可选）
        /// </summary>
        public string? Unit
        {
            get => unit;
            set => SetProperty(ref unit, value);
        }
    }
}
