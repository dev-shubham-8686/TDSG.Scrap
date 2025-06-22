using Serilog;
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

        public ReUseScrapApiCallJob(IHttpClientFactory httpClientFactory, IConfiguration configuration, IScrapMasterRepository scrapMasterRepository)
        {
            _httpClientFactory = httpClientFactory;
            _configuration = configuration;
            _scrapMasterRepository = scrapMasterRepository;
        }

        public async Task<string> GetDataAsync(string url)
        {
            var httpclient = _httpClientFactory.CreateClient();
            httpclient.DefaultRequestHeaders.Add("Authorization", _configuration["ApiAuthenticationCode"]);
            //httpclient.DefaultRequestHeaders.Add("Cookie", _configuration["ApiCookie"]);

            var response = await httpclient.GetAsync(url);
            response.EnsureSuccessStatusCode();
            return await response.Content.ReadAsStringAsync();
        }

        public async Task<List<ReUseScrapApiResponse>> GetReuseScrapDetailsAmount(string plantCode)
        {
            string baseUrl = _configuration["ApiUrls:GetReuseScrapDetailsAmount"];

            DateTime today = DateTime.Today;
            DateTime requestDate;

            DateTime? lastRunDate = await _scrapMasterRepository.GetLastRunTimeAsync("GetReuseScrapDetailsAmount", plantCode);

            if (lastRunDate == null || lastRunDate.Value.Date < today.Date)
            {
                requestDate = today.AddDays(-1);
            }
            else
            {
                requestDate = today;
            }

            string dateParam = requestDate.ToString("yyyyMMdd");
            string url = $"{baseUrl}?plant={plantCode.ToUpper()}&date={dateParam}";
            Log.Information($"{url}");
            var json = await GetDataAsync(url);
            Log.Information($"{json}");

            await _scrapMasterRepository.InsertJobRunLogAsync("GetReuseScrapDetailsAmount", DateTime.Now, plantCode);

            return JsonSerializer.Deserialize<List<ReUseScrapApiResponse>>(json);
        }

        public async Task ExecuteAsync()
        {
            Log.Information($"GetPlantCodes Started");
            List<string> plantCodes = await _scrapMasterRepository.GetPlantCodes();
            Log.Information($"GetPlantCodes Ended");

            foreach (string plantCode in plantCodes)
            {
                Log.Information($"GetReuseScrapDetailsAmount Started for Plant : {plantCode}");
                var data = await GetReuseScrapDetailsAmount(plantCode);
                Log.Information($"GetReuseScrapDetailsAmount Ended for Plant : {plantCode}");

                if (data == null || data.Count == 0)
                {
                    Log.Information($"Data is null or count is 0 for Plant : {plantCode}");
                    continue;
                }

                var netAmountData = data
                    .GroupBy(x => new { x.WERKS, x.KTEXT, x.MATNR, x.LGORT, x.MENGE })
                    .Select(g => new
                    {
                        PlantCode = g.Key.WERKS,
                        ScrapTicket = g.Key.KTEXT,
                        Material = g.Key.MATNR,
                        SAPArea = g.Key.LGORT,
                        Quantity = g.Key.MENGE,
                        NetAmount = g.Sum(x => x.BWART == "531" ? x.DMBTR : (x.BWART == "532" ? -x.DMBTR : 0)),
                        IsOnly532 = !g.Any(x => x.BWART == "531") && g.Any(x => x.BWART == "532")
                    })
                    .ToList();

                foreach (var net in netAmountData)
                {
                    Log.Information($"UpdateReuseScrapAmount Started for Plant : {plantCode}");
                    bool success = await _scrapMasterRepository.UpdateReuseScrapAmount(net.PlantCode, net.ScrapTicket, net.Material, net.SAPArea, net.Quantity, net.NetAmount, net.IsOnly532);
                    Log.Information($"UpdateReuseScrapAmount Ended for Plant : {plantCode} and was success or fail : {success}");
                }
            }
        }
    }
}
