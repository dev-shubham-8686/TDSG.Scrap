using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Serilog;
using TDSGScrapManagement.Substitute.Scheduler.Models;
using TDSGScrapManagement.Substitute.Scheduler.Services;

namespace TDSGScrapManagement.Substitute.Scheduler
{
    public class Program
    {
        public static async Task Main(string[] args)
        {
            var configuration = new ConfigurationBuilder()
                .SetBasePath(AppContext.BaseDirectory)
                .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
                .AddEnvironmentVariables()
                .Build();
            var logDirectory = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Logs");

            if (!Directory.Exists(logDirectory))
            {
                Directory.CreateDirectory(logDirectory);
            }

            string logFilePath = Path.Combine(logDirectory, $"log-.txt");

            Log.Logger = new LoggerConfiguration()
                .ReadFrom.Configuration(configuration)
                .MinimumLevel.Information()
                .WriteTo.File(logFilePath, rollingInterval: RollingInterval.Day,
                    rollOnFileSizeLimit: true,
                    retainedFileCountLimit: 7,
                    outputTemplate: "[{Timestamp:yyyy-MM-dd HH:mm:ss}] [{Level:u3}] {Message:lj}{NewLine}{Exception}")
                .CreateLogger();

            IHost host = CreateHostBuilder(args, configuration).Build();

            try
            {
                using (var scope = host.Services.CreateScope())
                {
                    var substitutionService = scope.ServiceProvider.GetRequiredService<SubstitutionService>();

                    Log.Information("Starting all scheduled jobs...");

                    await substitutionService.SubstitutionCheckAsync();

                    Log.Information("All scheduled jobs completed...");
                }
            }
            catch (Exception ex)
            {
                Log.Fatal(ex, "Unhandled Exception");
            }
            finally
            {
                await host.StopAsync();
                host.Dispose();
                Log.CloseAndFlush();
                Environment.Exit(0);
            }
        }

        static IHostBuilder CreateHostBuilder(string[] args, IConfiguration configuration) =>
            Host.CreateDefaultBuilder(args)
                .ConfigureServices((context, services) =>
                {
                    services.AddLogging(loggingBuilder =>
                    {
                        loggingBuilder.AddConsole();
                        loggingBuilder.AddSerilog();
                    });

                    services.AddDbContext<TDSGScrapManagementDbContext>(options =>
                        options.UseSqlServer(configuration.GetConnectionString("DefaultConnection")));

                    services.AddTransient<NotificationHelper>();
                    services.AddTransient<SubstitutionService>();
                   
                });
    }
}
