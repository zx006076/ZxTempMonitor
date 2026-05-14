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
using TempMonitor.Services.Interface;

namespace TempMonitor.Services.Implementation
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
                ToArrayAsync(cancellationToken);
        }
        public async Task<Device[]> GetOnlineDevicesAsync(CancellationToken cancellationToken = default)
        {
            using var dbContext = _dbContextFactory.CreateDbContext();
            return await dbContext.Devices
                .AsNoTracking()
                .Where(d => d.IsOnline)
                .ToArrayAsync(cancellationToken);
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
        public Task<ModbusPoint?> GetPointByIdAsync(int pointId, CancellationToken cancellationToken = default)
        {
            using var dbContext = _dbContextFactory.CreateDbContext();
            return dbContext.Points
                .AsNoTracking()
                .FirstOrDefaultAsync(p => p.Id == pointId, cancellationToken);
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
        public async Task<List<TemperatureRecord>> GetRecordsAsync(int deviceId, DateTime start, DateTime end, CancellationToken cancellationToken = default)
        {
            using var dbContext = _dbContextFactory.CreateDbContext();
            return await dbContext.TemperatureRecords
                .AsNoTracking()
                .Where(r => r.DeviceId == deviceId && r.Timestamp >= start && r.Timestamp <= end)
                .ToListAsync(cancellationToken);
        }
    }
}
