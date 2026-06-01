using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Logging.Configuration;
using Serilog;
using System;
using System.Configuration;
using System.Data;
using System.IO;
using System.Net;
using System.Threading.Tasks;
using System.Windows;
using TempMonitor.Data;
using TempMonitor.Services.Implementation;
using TempMonitor.Services.Interface;
using TempMonitor.ViewModels;
using TempMonitor.Views;
using TempMonitor.Views.UserControls;

namespace TempMonitor
{
    /// <summary>
    /// Interaction logic for App.xaml
    /// </summary>
    public partial class App : Application
    {
        public static IServiceProvider Services { get; private set; }
        public new static App Current => (App)Application.Current;

        protected override async void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);

            var configBuilder = new ConfigurationBuilder()
            .SetBasePath(AppContext.BaseDirectory)
            .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
            .Build();

            var serviceCollection = new ServiceCollection();
            ConfigureServices(serviceCollection, configBuilder);

            Services = serviceCollection.BuildServiceProvider();

            var deviceService = Services.GetRequiredService<DeviceService>();
            var historyService = Services.GetRequiredService<TemperatureHistoryService>();

            await deviceService.InitializeAsync();

            await deviceService.StartAsync();
            await historyService.StartAsync();

            var mainWindow = Services.GetRequiredService<MainWindow>();
            mainWindow.Show();
        }
        private void ConfigureServices(IServiceCollection services, IConfiguration configuration)
        {
            Log.Logger = new LoggerConfiguration()
                .ReadFrom.Configuration(configuration)
                .CreateLogger();
         
            services.AddLogging(builder =>
            {
                builder.ClearProviders(); // 清除默认提供程序
                builder.AddSerilog();
            });

            services.AddSingleton<IConfiguration>(configuration);

            services.AddDbContextFactory<AppDbContext>(options =>
                options.UseSqlite(GetConnectionString(configuration)));

            services.AddSingleton<IRepository, Repository>();
            services.AddSingleton<IModbusService, ModbusRtuService>();
            services.AddSingleton<SerialPortManager>();
            services.AddSingleton<DeviceService>();
            services.AddSingleton<TemperatureHistoryService>();

            services.AddTransient<MainWindow>();
            services.AddTransient<MainWindowVM>();

            services.AddTransient<TemperatureMonitorUC>();
            services.AddTransient<TemperatureMonitorUCVM>();

            services.AddTransient<DeviceManagementUC>();
            services.AddTransient<DeviceManagementUCVM>();
        }
        protected override async void OnExit(ExitEventArgs e)
        {
            if (Services is IDisposable disposable)
            {
                try
                {
                    var deviceService = Services.GetRequiredService<DeviceService>();
                    var historyService = Services.GetRequiredService<TemperatureHistoryService>();

                    await deviceService.StopAsync();
                    await historyService.StopAsync();
                }
                catch (Exception ex)
                {
                    Log.Error(ex, "停止后台服务失败");
                }

                disposable.Dispose();
            }

            Log.CloseAndFlush();

            base.OnExit(e);
        }
        private string GetConnectionString(IConfiguration configuration)
        {
            var section = configuration.GetSection("Database");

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

            return $"Data Source={dbPath};";
        }
    }
}
