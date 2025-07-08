using TDSGScrapManagement.Data.IRepositories;

namespace TDSGScrapManagementServices.Jobs
{
    public class SerialValidationBackgroundService : BackgroundService
    {
        private readonly ILogger<SerialValidationBackgroundService> _logger;
        private readonly IServiceProvider _serviceProvider;
        private readonly ISerialValidationQueue _queue;

        public SerialValidationBackgroundService(
            ILogger<SerialValidationBackgroundService> logger,
            IServiceProvider serviceProvider,
            ISerialValidationQueue queue)
        {
            _logger = logger;
            _serviceProvider = serviceProvider;
            _queue = queue;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            _logger.LogInformation("Serial Validation Background Service is running.");

            while (!stoppingToken.IsCancellationRequested)
            {
                try
                {
                    int scrapId = await _queue.WaitForItemAsync(stoppingToken);

                    using var scope = _serviceProvider.CreateScope();
                    var validator = scope.ServiceProvider.GetRequiredService<ISerialNumberValidator>();

                    await validator.ValidateSerialNumber(scrapId);
                }
                catch (OperationCanceledException)
                {
                    _logger.LogInformation("Serial Validation Background Service was canceled.");
                    break;
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Error occurred during serial number validation.");
                }
            }

            _logger.LogInformation("Serial Validation Background Service is stopping.");
        }
    }
}