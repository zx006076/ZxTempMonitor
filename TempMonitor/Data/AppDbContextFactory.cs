using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TempMonitor.Data
{
    /// <summary>
    /// 设计时工厂,用于在使用EFCore迁移时使用
    /// </summary>
    public class AppDbContextFactory : IDesignTimeDbContextFactory<AppDbContext>
    {
        public AppDbContext CreateDbContext(string[] args)
        {
            var config = new ConfigurationBuilder()
                .SetBasePath(Directory.GetCurrentDirectory())
                .AddJsonFile("appsettings.json", optional: false)
                .Build();

            var section = config.GetSection("Database");

            var mode = section["Mode"];
            var fileName = section["FileName"];

            string basePath = mode switch
            {
                "LocalAppData" => Path.Combine(
                    Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                    "TempMonitor"),

                "ProgramData" => Path.Combine(
                    Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData),
                    "TempMonitor"),

                _ => throw new InvalidOperationException($"未知的数据库存储模式: {mode}")
            };

            Directory.CreateDirectory(basePath);

            var dbPath = Path.Combine(basePath, fileName);

            var optionsBuilder = new DbContextOptionsBuilder<AppDbContext>();
            optionsBuilder.UseSqlite($"Data Source={dbPath};");

            return new AppDbContext(optionsBuilder.Options);
        }
    }
}
