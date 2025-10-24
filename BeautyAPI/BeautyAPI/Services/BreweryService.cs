using BeautyAPI.DTOs;
using BeautyAPI.Interfaces;
using BeautyAPI.Models;
using System.Text.Json;
using Microsoft.Extensions.Caching.Memory;
using BeautyAPI.Configuration;
using Microsoft.Extensions.Options;

namespace BeautyAPI.Services
{
    public class BreweryService : IBreweryService
    {
        private const string CacheKey = "OpenBrewery_All";
        private readonly HttpClient _http;
        private readonly IMemoryCache _cache;
        private readonly IBreweryRepository _repo;
        private readonly ILogger<BreweryService> _logger;
        private readonly ExternalApiSettings _apiSettings;

        public BreweryService(HttpClient http, IMemoryCache cache, IBreweryRepository repo, ILogger<BreweryService> logger, IOptions<ExternalApiSettings> options)
        {
            _http = http;
            _cache = cache;
            _repo = repo;
            _logger = logger;
            _apiSettings = options.Value;
        }


        public async Task<IEnumerable<BreweryDto>> GetBreweriesAsync(string? search = null)
        {
            var items = await _cache.GetOrCreateAsync(CacheKey, async entry =>
            {
                entry.AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(10);
                _logger.LogInformation("Cache miss — fetching from upstream API");
                var list = await FetchFromSourceAsync();
                await _repo.SetAllAsync(list);
                return list;
            });

            // Optional: if we already have repository up-to-date you could get from repo
            var result = items.AsEnumerable();

            if (!string.IsNullOrWhiteSpace(search))
            {
                search = search.Trim().ToLowerInvariant();
                result = result.Where(b =>
                    (b.Name ?? string.Empty).ToLowerInvariant().Contains(search) ||
                    (b.City ?? string.Empty).ToLowerInvariant().Contains(search) ||
                    (b.Phone ?? string.Empty).ToLowerInvariant().Contains(search)
                );
            }

            return result;
        }


        public async Task<IEnumerable<string>> AutocompleteAsync(string q, int limit = 10)
        {
            if (string.IsNullOrWhiteSpace(q)) return Enumerable.Empty<string>();

            var all = (await GetBreweriesAsync()).Where(b => !string.IsNullOrWhiteSpace(b.Name));
            q = q.Trim().ToLowerInvariant();
            return all.Select(b => b.Name)
            .Where(n => n!.ToLowerInvariant().StartsWith(q))
            .Distinct()
            .Take(limit);
        }


        private async Task<List<BreweryDto>> FetchFromSourceAsync()
        {
            // openbrewerydb endpoint — pages can be used to fetch more
            var url = _apiSettings.OpenBrewery;
            var resp = await _http.GetAsync(url);
            resp.EnsureSuccessStatusCode();
            var json = await resp.Content.ReadAsStringAsync();
            var opts = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
            var source = JsonSerializer.Deserialize<List<OpenBreweryResponse>>(json, opts) ?? new List<OpenBreweryResponse>();

            // map to DTO
            var mapped = source.Select(s => new BreweryDto
            {
                Id = s.id,
                Name = s.name,
                BreweryType = s.brewery_type,
                City = s.city,
                State = s.state,
                Country = s.country,
                Phone = s.phone,
                Latitude = s.latitude,
                Longitude = s.longitude
            }).ToList();

            return mapped;
        }

    }
}
