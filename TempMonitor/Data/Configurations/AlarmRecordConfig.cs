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
    public class AlarmRecordConfig : IEntityTypeConfiguration<AlarmRecord>
    {
        public void Configure(EntityTypeBuilder<AlarmRecord> builder)
        {
            builder.ToTable("T_AlarmRecord");

            builder.HasKey(a => a.Id);

            builder.Property(a => a.DeviceId).IsRequired();
            builder.Property(a => a.AlarmType).IsRequired();
            builder.Property(a => a.Temperature).IsRequired();
            builder.Property(a=>a.AlarmTime).IsRequired();

            builder.HasOne(a=>a.Device)
                .WithMany()
                .HasForeignKey(x => x.DeviceId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasIndex(a => a.AlarmTime);
            builder.HasIndex(a => new { a.DeviceId, a.AlarmType });
        }
    }
}
