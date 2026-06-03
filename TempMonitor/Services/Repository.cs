using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Internal;
using NModbus;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TempMonitor.Data;
using TempMonitor.Data.Entities;
using TempMonitor.Data.Entities.Enums;
using TempMonitor.Services.Interface;

namespace TempMonitor.Services
{
    public class Repository : IRepository
    {
        private readonly IDbContextFactory<AppDbContext> _dbContextFactory;
        public Repository(IDbContextFactory<AppDbContext> dbContextFactory)
        {
            _dbContextFactory = dbContextFactory;
        }
        public async Task<Device?> GetDeviceByIdAsync(int deviceId, CancellationToken cancellationToken = default)
        {
            using var dbContext = _dbContextFactory.CreateDbContext();
            return await dbContext.Devices
                .AsNoTracking()
                .FirstOrDefaultAsync(d => d.Id == deviceId, cancellationToken);
        }
        public async Task<Device[]> GetDevicesAsync(CancellationToken cancellationToken = default)
        {
            using var dbContext = _dbContextFactory.CreateDbContext();

            return await dbContext.Devices.
                AsNoTracking().
                Include(d => d.ModbusPoints).
                ToArrayAsync(cancellationToken);
        }
        public async Task AddDeviceAsync(Device device, CancellationToken cancellationToken = default)
        {
            using var dbContext = _dbContextFactory.CreateDbContext();

            await dbContext.Devices.AddAsync(device, cancellationToken);
            await dbContext.SaveChangesAsync(cancellationToken);
        }
        public async Task UpdateDeviceAsync(Device device, CancellationToken cancellationToken = default)
        {
            using var dbContext = _dbContextFactory.CreateDbContext();

            dbContext.Devices.Update(device);

            await dbContext.SaveChangesAsync(cancellationToken);
        }
        public async Task DeleteDeviceAsync(int deviceId, CancellationToken cancellationToken = default) 
        {
            using var dbContext = _dbContextFactory.CreateDbContext();

            var device = await dbContext.Devices.
                FirstOrDefaultAsync(d => d.Id == deviceId, cancellationToken);

            if (device != null)
            {
                dbContext.Devices.Remove(device);
                await dbContext.SaveChangesAsync(cancellationToken);
            }
        }


        public async Task<ModbusPoint[]> GetPointsByDeviceIdAsync(int deviceId, bool? isEnabled = null, CancellationToken cancellationToken = default) 
        {
            using var dbContext = _dbContextFactory.CreateDbContext();

            IQueryable<ModbusPoint> query = dbContext.Points
                .AsNoTracking()
                .Where(p => p.DeviceId == deviceId);

            if (isEnabled.HasValue) 
            {
                query = query.Where(p => p.IsEnabled == isEnabled.Value);
            }

            return await query.ToArrayAsync(cancellationToken);
        }
        public async Task<ModbusPoint[]> GetPointsAsync(CancellationToken cancellationToken = default) 
        {
            using var dbContext = _dbContextFactory.CreateDbContext();

            return await dbContext.Points
                .AsNoTracking()
                .ToArrayAsync(cancellationToken);
        }
        public async Task<ModbusPoint?> GetPointByIdAsync(int pointId, CancellationToken cancellationToken = default)
        {
            using var dbContext = _dbContextFactory.CreateDbContext();
            return await dbContext.Points
                .AsNoTracking()
                .FirstOrDefaultAsync(p => p.Id == pointId, cancellationToken);
        }
        public async Task AddPointAsync(ModbusPoint point, CancellationToken cancellationToken = default) 
        {
            using var dbContext = _dbContextFactory.CreateDbContext();

            bool exists = await dbContext.Devices
                .AnyAsync(d => d.Id == point.DeviceId);
            if (!exists)
            {
                throw new Exception("设备不存在");
            }

            await dbContext.Points.AddAsync(point,cancellationToken);
            await dbContext.SaveChangesAsync(cancellationToken);
        }
        public async Task UpdatePointAsync(ModbusPoint point, CancellationToken cancellationToken = default) 
        {
            using var dbContext = _dbContextFactory.CreateDbContext();

            dbContext.Points.Update(point);

            await dbContext.SaveChangesAsync(cancellationToken);
        }
        public async Task DeletePointAsync(int pointId, CancellationToken cancellationToken = default)
        {
            using var dbContext = _dbContextFactory.CreateDbContext();

            var point = await dbContext.Points.FirstOrDefaultAsync(p => p.Id == pointId, cancellationToken);

            if (point != null)
            {
                dbContext.Points.Remove(point);
                await dbContext.SaveChangesAsync(cancellationToken);
            }
        }


        public async Task<List<TemperatureRecord>> GetLatestRecordsAsync(int deviceId, int count, CancellationToken cancellationToken = default)
        {
            using var dbContext = _dbContextFactory.CreateDbContext();
            return await dbContext.TemperatureRecords
                .AsNoTracking()
                .Where(r => r.DeviceId == deviceId)
                .OrderByDescending(r => r.Timestamp)
                .Take(count)
                .ToListAsync(cancellationToken);
        }
        public async Task<List<TemperatureRecord>> GetRecordsByTimeRangeAsync(int deviceId, DateTime start, DateTime end, CancellationToken cancellationToken = default)
        {
            using var dbContext = _dbContextFactory.CreateDbContext();
            return await dbContext.TemperatureRecords
                .AsNoTracking()
                .Where(r => r.DeviceId == deviceId && r.Timestamp >= start && r.Timestamp <= end)
                .ToListAsync(cancellationToken);
        }
        public async Task AddRecordAsync(TemperatureRecord record, CancellationToken cancellationToken = default) 
        {
            using var dbContext = _dbContextFactory.CreateDbContext();

            await dbContext.TemperatureRecords.AddAsync(record,cancellationToken);
            await dbContext.SaveChangesAsync(cancellationToken);
        }
        public async Task AddRecordsAsync(List<TemperatureRecord> records, CancellationToken cancellationToken = default)
        {
            using var dbContext = _dbContextFactory.CreateDbContext();
          
            await dbContext.TemperatureRecords.AddRangeAsync(records, cancellationToken);
            await dbContext.SaveChangesAsync(cancellationToken);
        }


        public async Task AddAlarmRecordAsync(AlarmRecord alarmRecord, CancellationToken cancellationToken = default) 
        {
            using var dbContext = _dbContextFactory.CreateDbContext();

            await dbContext.AlarmRecords.AddAsync(alarmRecord, cancellationToken);
            await dbContext.SaveChangesAsync(cancellationToken);
        }
        public async Task<List<AlarmRecord>> GetAlarmRecordsAsync(int? deviceId, AlarmType? alarmType, DateTime startTime, DateTime endTime, CancellationToken cancellationToken = default) 
        {
            using var dbContext = _dbContextFactory.CreateDbContext();

            var query = dbContext.AlarmRecords
                .AsNoTracking()
                .Include(x=>x.Device)
                .AsQueryable();

            if (deviceId.HasValue)
            {
                query = query.Where(x => x.DeviceId == deviceId.Value);
            }
            if (alarmType.HasValue)
            {
                query = query.Where(x => x.AlarmType == alarmType.Value);
            }

            query = query.Where(x => x.AlarmTime >= startTime && x.AlarmTime <= endTime);

            return await query
                .OrderByDescending(x => x.AlarmTime)
                .ToListAsync(cancellationToken);
        }
    }
}
