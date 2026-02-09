using ASP_Hw_3._0.Models;
using System.Text.Json;

namespace ASP_Hw_3._0.Services
{
    public class OmdbService
    {
        private readonly HttpClient _httpClient;
        private const string ApiKey = "350b0ec3";

        public OmdbService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<Movie?> GetMovieByTitleAsync(string title)
        {
            var url = $"https://www.omdbapi.com/?apikey={ApiKey}&t={title}";
            var response = await _httpClient.GetAsync(url);

            if (!response.IsSuccessStatusCode)
                return null;

            var json = await response.Content.ReadAsStringAsync();
            return JsonSerializer.Deserialize<Movie>(json);
        }
    }
}
