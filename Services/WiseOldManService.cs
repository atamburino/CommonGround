using System.Text.Json;
using csharp.Models.WiseOldMan;
using Microsoft.Extensions.Caching.Memory;

namespace csharp.Services;

public class WiseOldManService
{
    private readonly HttpClient _httpClient;
    private readonly ILogger<WiseOldManService> _logger;
    private readonly IMemoryCache _cache;
    private const string BaseUrl = "https://api.wiseoldman.net/v2/";
    private static readonly TimeSpan CacheDuration = TimeSpan.FromMinutes(10);

    public WiseOldManService(HttpClient httpClient, ILogger<WiseOldManService> logger, IMemoryCache cache)
    {
        _httpClient = httpClient;
        _logger = logger;
        _cache = cache;

        // Set the base address and user agent (recommended by Wise Old Man docs)
        _httpClient.BaseAddress = new Uri(BaseUrl);
        _httpClient.DefaultRequestHeaders.Add("User-Agent", "CSharpLearningProject/1.0");
    }

    public async Task<Player?> GetPlayerStatsAsync(string username)
    {
        var cacheKey = $"player_{username.ToLower()}";

        // Try to get from cache first
        if (_cache.TryGetValue(cacheKey, out Player? cachedPlayer))
        {
            _logger.LogInformation("Cache hit for player: {Username}", username);
            return cachedPlayer;
        }

        try
        {
            _logger.LogInformation("Cache miss - Fetching stats for player: {Username}", username);

            // Make the HTTP GET request
            var response = await _httpClient.GetAsync($"players/{username}");

            // Ensure the request was successful
            response.EnsureSuccessStatusCode();

            // Read the response content as a string
            var jsonContent = await response.Content.ReadAsStringAsync();

            // Deserialize JSON to C# object
            var player = JsonSerializer.Deserialize<Player>(jsonContent, new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true // Allows "Username" to match "username"
            });

            // Store in cache
            if (player != null)
            {
                _cache.Set(cacheKey, player, CacheDuration);
                _logger.LogInformation("Cached player data for {Username}", username);
            }

            return player;
        }
        catch (HttpRequestException ex)
        {
            _logger.LogError(ex, "Error fetching player stats for {Username}", username);
            return null;
        }
        catch (JsonException ex)
        {
            _logger.LogError(ex, "Error deserializing player data for {Username}", username);
            return null;
        }
    }

    public async Task<Group?> GetGroupDetailsAsync(int groupId)
    {
        var cacheKey = $"group_{groupId}";

        // Try to get from cache first
        if (_cache.TryGetValue(cacheKey, out Group? cachedGroup))
        {
            _logger.LogInformation("Cache hit for group: {GroupId}", groupId);
            return cachedGroup;
        }

        try
        {
            _logger.LogInformation("Cache miss - Fetching group details for ID: {GroupId}", groupId);

            var response = await _httpClient.GetAsync($"groups/{groupId}");
            response.EnsureSuccessStatusCode();

            var jsonContent = await response.Content.ReadAsStringAsync();
            var group = JsonSerializer.Deserialize<Group>(jsonContent, new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            });

            // Store in cache
            if (group != null)
            {
                _cache.Set(cacheKey, group, CacheDuration);
                _logger.LogInformation("Cached group data for {GroupId}", groupId);
            }

            return group;
        }
        catch (HttpRequestException ex)
        {
            _logger.LogError(ex, "Error fetching group {GroupId}", groupId);
            return null;
        }
        catch (JsonException ex)
        {
            _logger.LogError(ex, "Error deserializing group data for {GroupId}", groupId);
            return null;
        }
    }

    public async Task<List<Record>?> GetGroupRecordsAsync(int groupId, string period, string metric = "overall", int limit = 50)
    {
        var cacheKey = $"group_{groupId}_records_{period}_{metric}_{limit}";

        // Try to get from cache first
        if (_cache.TryGetValue(cacheKey, out List<Record>? cachedRecords))
        {
            _logger.LogInformation("Cache hit for group records: {GroupId}, Period: {Period}", groupId, period);
            return cachedRecords;
        }

        try
        {
            _logger.LogInformation("Cache miss - Fetching group records for ID: {GroupId}, Period: {Period}", groupId, period);

            var response = await _httpClient.GetAsync($"groups/{groupId}/records?period={period}&metric={metric}&limit={limit}");
            response.EnsureSuccessStatusCode();

            var jsonContent = await response.Content.ReadAsStringAsync();
            var records = JsonSerializer.Deserialize<List<Record>>(jsonContent, new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            });

            // Store in cache
            if (records != null)
            {
                _cache.Set(cacheKey, records, CacheDuration);
                _logger.LogInformation("Cached {Count} records for group {GroupId}", records.Count, groupId);
            }

            return records;
        }
        catch (HttpRequestException ex)
        {
            _logger.LogError(ex, "Error fetching records for group {GroupId}", groupId);
            return null;
        }
        catch (JsonException ex)
        {
            _logger.LogError(ex, "Error deserializing records data for group {GroupId}", groupId);
            return null;
        }
    }
}
