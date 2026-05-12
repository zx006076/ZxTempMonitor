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
    public class DeviceConfig : IEntityTypeConfiguration<Device>
    {
        public void Configure(EntityTypeBuilder<Device> builder)
        {
            builder.ToTable("T_Device");

            builder.HasKey(x => x.Id);

            builder.Property(x => x.DeviceName).IsRequired().HasMaxLength(20);
            builder.Property(x => x.PortName).IsRequired();
            builder.Property(x => x.SlaveId).IsRequired();
            builder.Property(x => x.CreatedTime).IsRequired();

            builder.HasIndex(x => new
            {
                x.PortName,
                x.SlaveId
            }).IsUnique();

            builder.HasIndex(x => x.IsOnline);
            builder.HasIndex(x => x.CreatedTime);
        }
    }
}
