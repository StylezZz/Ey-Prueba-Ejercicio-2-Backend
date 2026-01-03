using BackendEjercicio2.Data;
using Microsoft.EntityFrameworkCore;
using System.Text;
using System.Text.Json;

namespace BackendEjercicio2.Services
{
    public class RiskService : IRiskService
    {
        private readonly db _context;
        private readonly HttpClient _httpClient;
        private readonly IConfiguration _config;

        public RiskService(
            db context,
            HttpClient httpClient,
            IConfiguration config
        )
        {
            _context = context;
            _httpClient = httpClient;
            _config = config;
        }

        public async Task<object> RunRiskAsync(int providerId)
        {
            return await ExecuteRiskSearchAsync(providerId, "all");
        }

        public async Task<object> RunRiskBySourceAsync(int providerId, string source)
        {
            var validSources = new[] { "ofac", "offshore-leaks", "world-bank", "all" };

            if (!validSources.Contains(source.ToLower()))
                throw new ArgumentException($"Source inválida. Opciones válidas: {string.Join(", ", validSources)}");

            return await ExecuteRiskSearchAsync(providerId, source);
        }

        private async Task<object> ExecuteRiskSearchAsync(int providerId, string source)
        {
            var provider = await _context.Providers
                .FirstOrDefaultAsync(p => p.Id == providerId);

            if (provider == null)
                throw new Exception("Provider no encontrado");

            var payload = new
            {
                entity_name = provider.LegalName
            };

            var json = JsonSerializer.Serialize(payload);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            _httpClient.DefaultRequestHeaders.Clear();
            _httpClient.DefaultRequestHeaders.Add(
                "x-api-key",
                _config["PythonApi:ApiKey"]
            );

            var baseUrl = _config["PythonApi:BaseUrl"];
            var endpoint = source == "all" ? "/api/v1/search/all" : $"/api/v1/search/{source}";

            var response = await _httpClient.PostAsync(
                $"{baseUrl}{endpoint}",
                content
            );

            if (!response.IsSuccessStatusCode)
                throw new Exception("Error en screening externo");

            var body = await response.Content.ReadAsStringAsync();

            return JsonSerializer.Deserialize<object>(body);
        }
    }
}