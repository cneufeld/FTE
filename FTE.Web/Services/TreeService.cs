using System.Text.Json;
using FTE.Web.Models;

namespace FTE.Web.Services;

public class TreeService
{
    private readonly HttpClient _httpClient;
    private const string ApiUrl = "https://data.edmonton.ca/resource/eecg-fc54.json";

    public TreeService(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task<List<TreeData>> GetFruitTreesAsync(int limit = 100)
    {
        try
        {
            var url = $"{ApiUrl}?bears_edible_fruit=true&$limit={limit}";
            var response = await _httpClient.GetAsync(url);
            response.EnsureSuccessStatusCode();

            var content = await response.Content.ReadAsStringAsync();
            var trees = JsonSerializer.Deserialize<List<TreeData>>(content, new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            });

            return trees ?? new List<TreeData>();
        }
        catch
        {
            return new List<TreeData>();
        }
    }

    public async Task<List<TreeData>> SearchTreesAsync(string? neighbourhood = null, string? species = null, int limit = 100)
    {
        try
        {
            var queryParams = new List<string> { "bears_edible_fruit=true", $"$limit={limit}" };

            if (!string.IsNullOrWhiteSpace(neighbourhood))
                queryParams.Add($"neighbourhood_name={Uri.EscapeDataString(neighbourhood)}");

            if (!string.IsNullOrWhiteSpace(species))
                queryParams.Add($"species={Uri.EscapeDataString(species)}");

            var url = $"{ApiUrl}?{string.Join("&", queryParams)}";
            var response = await _httpClient.GetAsync(url);
            response.EnsureSuccessStatusCode();

            var content = await response.Content.ReadAsStringAsync();
            var trees = JsonSerializer.Deserialize<List<TreeData>>(content, new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            });

            return trees ?? new List<TreeData>();
        }
        catch
        {
            return new List<TreeData>();
        }
    }
}
