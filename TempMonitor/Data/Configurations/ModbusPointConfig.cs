using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TempMonitor.Data.Entities;

namespace TempMonitor.Data.Configurations
{
    public class ModbusPointConfig : IEntityTypeConfiguration<ModbusPoint>
    {
        public void Configure(EntityTypeBuilder<ModbusPoint> builder)
        {
            builder.ToTable("T_ModbusPoint");

            builder.HasKey(x => x.Id);

            builder.Property(x => x.DeviceId).IsRequired();
            builder.Property(x => x.PointName).IsRequired().HasMaxLength(20);
            builder.Property(x => x.Address).IsRequired();
            builder.Property(x => x.RegisterType).IsRequired().HasConversion<int>();
            builder.Property(x => x.DataType).IsRequired().HasConversion<int>();
            builder.Property(x => x.IsEnabled).IsRequired();

            builder.HasOne(x => x.Device)
                .WithMany(d => d.ModbusPoints)
                .HasForeignKey(x => x.DeviceId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasIndex(x => x.DeviceId);
            builder.HasIndex(x => new { x.DeviceId, x.Address }).IsUnique();
        }
    }
}
