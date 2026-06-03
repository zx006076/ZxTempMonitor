using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TempMonitor.Data.Entities;
using TempMonitor.Data.Entities.Enums;

namespace TempMonitor.Services.Interface
{
    public interface IRepository
    {
        /// <summary>
        /// 获取单个设备
        /// </summary>
        /// <param name="deviceId">设备Id</param>
        /// <returns></returns>
        Task<Device?> GetDeviceByIdAsync(int deviceId, CancellationToken cancellationToken = default);
        /// <summary>
        /// 获取所有设备
        /// </summary>
        /// <returns></returns>
        Task<Device[]> GetDevicesAsync(CancellationToken cancellationToken = default);
        /// <summary>
        /// 添加设备
        /// </summary>
        /// <param name="device">设备实体</param>
        Task AddDeviceAsync(Device device, CancellationToken cancellationToken = default);
        /// <summary>
        /// 修改指定设备信息
        /// </summary>
        /// <param name="device">设备实体</param>
        Task UpdateDeviceAsync(Device device, CancellationToken cancellationToken = default);
        /// <summary>
        /// 删除指定设备
        /// </summary>
        /// <param name="deviceId">设备Id</param>
        Task DeleteDeviceAsync(int deviceId, CancellationToken cancellationToken = default);


        /// <summary>
        /// 查询指定设备有哪些点位
        /// </summary>
        /// <param name="deviceId">设备Id</param>
        /// <param name="isEnabled">可选的参数 true=只查启用 false=只查禁用 null=不过滤(全部)</param>
        /// <returns></returns>
        Task<ModbusPoint[]> GetPointsByDeviceIdAsync(int deviceId, bool? isEnabled = null, CancellationToken cancellationToken = default);
        /// <summary>
        /// 获取所有点位
        /// </summary>
        /// <returns></returns>
        Task<ModbusPoint[]> GetPointsAsync(CancellationToken cancellationToken = default);
        /// <summary>
        /// 获取单个点位
        /// </summary>
        /// <param name="pointId">点位Id</param>
        /// <returns></returns>
        Task<ModbusPoint?> GetPointByIdAsync(int pointId, CancellationToken cancellationToken = default);
        /// <summary>
        /// 添加点位
        /// </summary>
        /// <param name="point">点位实体</param>
        /// <returns></returns>
        Task AddPointAsync(ModbusPoint point, CancellationToken cancellationToken = default);
        /// <summary>
        /// 修改指定点位信息
        /// </summary>
        /// <param name="point">点位实体</param>
        /// <returns></returns>
        Task UpdatePointAsync(ModbusPoint point, CancellationToken cancellationToken = default);
        /// <summary>
        /// 删除指定点位
        /// </summary>
        /// <param name="id">点位Id</param>
        /// <returns></returns>
        Task DeletePointAsync(int pointId, CancellationToken cancellationToken = default);


        /// <summary>
        /// 查询指定设备最近N条数据
        /// </summary>
        /// <param name="deviceId">设备id</param>
        /// <param name="count">数据条数</param>
        /// <returns></returns>
        Task<List<TemperatureRecord>> GetLatestRecordsAsync(int deviceId, int count, CancellationToken cancellationToken = default);
        /// <summary>
        /// 按时间范围查询设备近期数据
        /// </summary>
        /// <param name="deviceId">设备id</param>
        /// <param name="start">开始时间</param>
        /// <param name="end">结束时间</param>
        /// <returns></returns>
        Task<List<TemperatureRecord>> GetRecordsByTimeRangeAsync(int deviceId, DateTime start, DateTime end, CancellationToken cancellationToken = default);
        /// <summary>
        /// 添加一条温度记录
        /// </summary>
        /// <param name="record">温度记录实体</param>
        /// <returns></returns>
        Task AddRecordAsync(TemperatureRecord record, CancellationToken cancellationToken = default);
        /// <summary>
        /// 添加多条温度记录
        /// </summary>
        /// <param name="records">温度记录列表</param>
        /// <returns></returns>
        Task AddRecordsAsync(List<TemperatureRecord> records, CancellationToken cancellationToken = default);


        /// <summary>
        /// 添加一条报警记录
        /// </summary>
        /// <param name="alarmRecord">报警记录实体</param>
        /// <returns></returns>
        Task AddAlarmRecordAsync(AlarmRecord alarmRecord, CancellationToken cancellationToken = default);
        /// <summary>
        /// 获取报警记录
        /// </summary>
        /// <param name="deviceId">设备Id(可选)</param>
        /// <param name="alarmType">报警类型(可选)</param>
        /// <param name="startTime">开始时间</param>
        /// <param name="EndTime">结束时间</param>
        /// <returns></returns>
        Task<List<AlarmRecord>> GetAlarmRecordsAsync(int? deviceId, AlarmType? alarmType, DateTime startTime, DateTime EndTime, CancellationToken cancellationToken = default);
    }
}
