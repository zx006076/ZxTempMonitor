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
    public class TemperatureRecordConfig : IEntityTypeConfiguration<TemperatureRecord>
    {
        public void Configure(EntityTypeBuilder<TemperatureRecord> builder)
        {
            builder.ToTable("T_TemperatureRecord");

            builder.HasKey(x => x.Id);

            builder.Property(x => x.DeviceId).IsRequired();
            builder.Property(x => x.Temperature).IsRequired();
            builder.Property(x => x.Timestamp).IsRequired();


            builder.HasOne<Device>(x => x.Device)
                .WithMany()
                .HasForeignKey(x => x.DeviceId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasIndex(x => new { x.DeviceId, x.Timestamp });
            builder.HasIndex(x => x.Timestamp);
        }
    }
}
