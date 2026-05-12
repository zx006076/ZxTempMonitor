using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TempMonitor.Data.Entities;

namespace TempMonitor.Services.Interface
{
    public interface IRepository
    {
        /// <summary>
        /// 获取单个设备
        /// </summary>
        /// <param name="id">设备id</param>
        /// <returns></returns>
        Task<Device?> GetDeviceByIdAsync(int id, CancellationToken cancellationToken = default);
        /// <summary>
        /// 获取所有设备
        /// </summary>
        /// <returns></returns>
        Task<Device[]> GetDevicesAsync(CancellationToken cancellationToken = default);
        /// <summary>
        /// 获取在线设备
        /// </summary>
        /// <returns></returns>
        Task<Device[]> GetOnlineDevicesAsync(CancellationToken cancellationToken = default);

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
        Task<List<TemperatureRecord>> GetRecordsAsync(int deviceId, DateTime start, DateTime end, CancellationToken cancellationToken = default);

    }
}
