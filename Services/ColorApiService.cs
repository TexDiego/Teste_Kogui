using System.Diagnostics;
using System.Text.Json;
using Teste_Kogui.Models;

namespace Teste_Kogui.Services
{
    public class ColorApiService
    {
        private readonly HttpClient _httpClient;

        public ColorApiService()
        {
            _httpClient = new HttpClient
            {
                BaseAddress = new Uri("https://www.thecolorapi.com/")
            };
        }

        public async Task<string?> GetColorNameAsync(string hex)
        {
            hex = hex.TrimStart('#');
            var response = await _httpClient.GetAsync($"id?hex={hex}");
            response.EnsureSuccessStatusCode();

            var json = await response.Content.ReadAsStringAsync();

            using var doc = JsonDocument.Parse(json);
            var root = doc.RootElement;

            if (root.TryGetProperty("name", out var nameProp))
            {
                return nameProp.GetProperty("value").GetString();
            }

            return null;
        }
    }
}