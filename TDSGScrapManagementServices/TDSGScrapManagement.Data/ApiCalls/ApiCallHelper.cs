using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using System.Text;
using TDSGScrapManagement.Model.Models;

namespace TDSGScrapManagement.Data.ApiCalls
{
    public class ApiCallHelper
    {
        private readonly IConfiguration _configuration;
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly ILogger<ApiCallHelper> _logger;
        public ApiCallHelper(IConfiguration configuration, IHttpClientFactory httpClientFactory, ILogger<ApiCallHelper> logger)
        {
            _configuration = configuration;
            _httpClientFactory = httpClientFactory;
            _logger = logger;
        }

        public async Task<string> GetCSRFTokenAsync()
        {
            string csrfToken = string.Empty;

            try
            {
                var client = _httpClientFactory.CreateClient();

                var request = new HttpRequestMessage(HttpMethod.Get, _configuration["ApiUrls:ValidateSerialNumber"]);
                request.Headers.Add("X-CSRF-Token", "fetch");
                request.Headers.Add("Authorization", _configuration["ApiAuthenticationCode"]);
                request.Headers.Add("Cookie", _configuration["ApiCookie"]);

                _logger.LogInformation("CSRF Token Get Call");

                var response = await client.SendAsync(request);
                if (response.IsSuccessStatusCode)
                {
                    if (response.Headers.TryGetValues("x-csrf-token", out var tokenValues))
                    {
                        csrfToken = tokenValues.FirstOrDefault();
                        _logger.LogInformation("CSRF Token Found: {Token}", csrfToken);
                    }
                    else
                    {
                        _logger.LogWarning("CSRF Token header missing in response");
                    }
                }
                else
                {
                    _logger.LogWarning("CSRF Token request failed with status code: {StatusCode}", response.StatusCode);
                    var errorContent = await response.Content.ReadAsStringAsync();
                    _logger.LogWarning("Response content: {Content}", errorContent);
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching CSRF token");
            }

            return csrfToken;
        }

        public async Task<string> GetDataAsync(string url)
        {
            var httpclient = _httpClientFactory.CreateClient();

            var response = await httpclient.GetAsync(url);
            response.EnsureSuccessStatusCode();
            return await response.Content.ReadAsStringAsync();
        }

        public async Task<int> ValidateSerialNumbers(string plantCode, string materialCode, string storageLocation, string serialNumber = "X")
        {
            string baseUrl = _configuration["ApiUrls:ValidateSerialNumber"];

            string url = $"{baseUrl}?plant={plantCode.ToUpper()}&material={materialCode}&storage_location={storageLocation}&serial_number={serialNumber}";

            var json = await GetDataAsync(url);
            var result = JsonConvert.DeserializeObject<List<ValidateSerialNumberResponse>>(json);

            return result?.FirstOrDefault()?.Quantity ?? 0;
        }

        public async Task<string> PostScrapDetails(
            string scrapTicketNo,
            string plantCode,
            string materialCode,
            string storageLocation,
            int quantity,
            string flag,
            string requesterID,
            string serialNumber = "X",
            string batch = "X",
            string valuation = "X",
            string gLCode = "X",
            string costCenter = "X",
            string assetCode = "X")
        {
            try
            {
                var httpClient = _httpClientFactory.CreateClient();
                string csrfToken = await GetCSRFTokenAsync();

                if (!string.IsNullOrEmpty(csrfToken))
                {
                    var request = new HttpRequestMessage(HttpMethod.Post, _configuration["ApiUrls:PostScrapDetails"]);
                    request.Headers.Add("X-CSRF-Token", csrfToken);
                    request.Headers.Add("Authorization", _configuration["ApiAuthenticationCode"]);
                    request.Headers.Add("Cookie", _configuration["ApiCookie"]);

                    var payload = new
                    {
                        ZSCR_TICKET_NO = scrapTicketNo,
                        PLANT = plantCode,
                        MATERIAL = materialCode,
                        LGORT = storageLocation,
                        MATERIAL_QTY = quantity,
                        FLAG = flag,
                        SERIALNO = serialNumber,
                        BATCH = batch,
                        VALUATION = valuation,
                        GL_ACCOUNT = gLCode,
                        COSTCENTER = costCenter,
                        ASSET_CODE = assetCode,
                        REQUESTER_ID = requesterID
                    };

                    request.Content = new StringContent(JsonConvert.SerializeObject(payload), Encoding.UTF8, "application/json");

                    _logger.LogInformation("F-47 Post Request Sent");

                    var response = await httpClient.SendAsync(request);
                    response.EnsureSuccessStatusCode();
                    if (response.IsSuccessStatusCode)
                    {

                        var result = await response.Content.ReadAsStringAsync();
                        _logger.LogInformation("F-47 Post Response Received");

                        var postResponse = JsonConvert.DeserializeObject<PostScrapDetailsApiResponse>(result);
                        _logger.LogInformation($"SAP Message: {postResponse.MESSAGE}");
                        _logger.LogInformation($"SAP Document No: {postResponse.DOC_NO}");

                        if (postResponse.MESSAGE == "success")
                        {
                            return postResponse.DOC_NO;
                        }
                        else
                        {

                        }
                    }
                    else
                    {
                        _logger.LogWarning("POST request failed with status code: {StatusCode}", response.StatusCode);
                        var errorContent = await response.Content.ReadAsStringAsync();
                        _logger.LogWarning("Response content: {Content}", errorContent);
                        return "POST_FAILED";
                    }

                    return "POST_FAILED";

                }
                else
                {
                    _logger.LogInformation("CSRF token is empty.");
                    return "CSRF_FAILED";
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"PostScrapDetails Error: {ex}");
                return "EXCEPTION";
            }
        }
    }
}
