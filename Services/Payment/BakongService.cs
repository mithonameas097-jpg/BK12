using System.Net.Http.Headers;

namespace _bk12.Services.Payment
{
    public class BakongService
    {
        private readonly IConfiguration _configuration;
        private readonly HttpClient _httpClient;
        public BakongService(IConfiguration configuration, HttpClient httpClient)
        {
            _httpClient = httpClient;
            _configuration = configuration;

            string? baseUrl = _configuration["Bakong:BaseUrl"];
            string? token = _configuration["Bakong:Token"];
            if (string.IsNullOrWhiteSpace(baseUrl) || string.IsNullOrWhiteSpace(token))
            {
                throw new InvalidOperationException("Bakong configuration is missing");
            }
            _httpClient.BaseAddress = new Uri(baseUrl.TrimEnd('/') + "/");

            _httpClient.DefaultRequestHeaders.Authorization =
                new AuthenticationHeaderValue("Bearer", token);
        }
        
    }
}
