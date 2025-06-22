namespace TDSGScrapManagementServices.Jobs
{
    public static class HangfireJobHelper
    {
        public static async Task RunReUseScrapApiCallJob()
        {
            using var scope = CreateScope();
            var job = scope.ServiceProvider.GetRequiredService<ReUseScrapApiCallJob>();
            await job.ExecuteAsync();
        }

        private static IServiceScope CreateScope()
        {
            var provider = AppBuilderContainer.ServiceProvider;
            return provider.CreateScope();
        }
    }

    public static class AppBuilderContainer
    {
        public static IServiceProvider ServiceProvider { get; set; }
    }
}