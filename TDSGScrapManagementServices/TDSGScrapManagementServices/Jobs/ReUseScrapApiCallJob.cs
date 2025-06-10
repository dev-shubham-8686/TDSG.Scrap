using System.Text.Json;
using TDSGScrapManagement.Data.IRepositories;
using TDSGScrapManagement.Model.Models;

namespace TDSGScrapManagementServices.Jobs
{
    public class ReUseScrapApiCallJob
    {
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly IConfiguration _configuration;
        private readonly IScrapMasterRepository _scrapMasterRepository;
        private DateTime? _lastRunDate;

        public ReUseScrapApiCallJob(IHttpClientFactory httpClientFactory, IConfiguration configuration, IScrapMasterRepository scrapMasterRepository)
        {
            _httpClientFactory = httpClientFactory;
            _configuration = configuration;
            _scrapMasterRepository = scrapMasterRepository;
        }

        public async Task<string> GetDataAsync(string url)
        {
            var httpclient = _httpClientFactory.CreateClient();

            var response = await httpclient.GetAsync(url);
            response.EnsureSuccessStatusCode();
            return await response.Content.ReadAsStringAsync();
        }

        public async Task<List<ReUseScrapApiResponse>> GetReuseScrapDetailsAmount(string plantCode)
        {
            string baseUrl = _configuration["ApiUrls:GetReuseScrapDetailsAmount"];

            DateTime today = DateTime.Today;
            DateTime requestDate;

            if (_lastRunDate == null || _lastRunDate.Value.Date < today)
            {
                requestDate = today.AddDays(-1);
            }
            else
            {
                requestDate = today;
            }

            string dateParam = requestDate.ToString("yyyyMMdd");
            string url = $"{baseUrl}?plant={plantCode.ToUpper()}&date={dateParam}";

            var json = await GetDataAsync(url);

            _lastRunDate = DateTime.Now;

            return JsonSerializer.Deserialize<List<ReUseScrapApiResponse>>(json);
        }

        public async Task ExecuteAsync()
        {
            List<string> plantCodes = await _scrapMasterRepository.GetPlantCodes();

            foreach (string plantCode in plantCodes)
            {
               var data = await GetReuseScrapDetailsAmount(plantCode);

                //TODO : update reuse Amount
                // add logging
            }
        }
    }
}
