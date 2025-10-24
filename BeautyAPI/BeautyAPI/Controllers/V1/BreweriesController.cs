using BeautyAPI.DTOs;
using BeautyAPI.Interfaces;
using BeautyAPI.Infrastructure;
using Microsoft.AspNetCore.Mvc;

namespace BeautyAPI.Controllers.V1;

[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/[controller]")]
public class BreweriesController : ControllerBase
{
    private readonly IBreweryService _service;
    private readonly ILogger<BreweriesController> _logger;

    public BreweriesController(IBreweryService service, ILogger<BreweriesController> logger)
    {
        _service = service;
        _logger = logger;
    }

    /// <summary>
    /// Returns a paginated, searchable, and sortable list of breweries.
    /// </summary>
    /// <param name="search">Optional text to search by name, city, or phone.</param>
    /// <param name="sort">Sort by: name | city | distance</param>
    /// <param name="lat">Latitude (for distance sort)</param>
    /// <param name="lon">Longitude (for distance sort)</param>
    /// <param name="page">Page number (default 1)</param>
    /// <param name="pageSize">Page size (default 25)</param>
    [HttpGet]
    public async Task<IActionResult> Get(
        [FromQuery] string? search,
        [FromQuery] string? sort,
        [FromQuery] double? lat,
        [FromQuery] double? lon,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 25)
    {
        var items = (await _service.GetBreweriesAsync(search)).ToList();

        // Sorting
        items = (sort ?? string.Empty).ToLowerInvariant() switch
        {
            "name" => items.OrderBy(x => x.Name).ToList(),
            "city" => items.OrderBy(x => x.City).ToList(),
            "distance" when lat.HasValue && lon.HasValue =>
                items.OrderBy(x =>
                    DistanceCalculator.DistanceKm(lat, lon, x.Latitude, x.Longitude)
                    ?? double.MaxValue).ToList(),
            _ => items
        };

        // Pagination
        var total = items.Count;
        var paged = items.Select(x => new BreweryListItemDto
        {
            Name = x.Name,
            City = x.City,
            Phone = x.Phone
        }).Skip((page - 1) * pageSize).Take(pageSize);

        return Ok(new { total, page, pageSize, data = paged });
    }

    /// <summary>
    /// Returns brewery name suggestions for autocomplete.
    /// </summary>
    /// <param name="q">Query string</param>
    /// <param name="limit">Max results (default 10)</param>
    [HttpGet("autocomplete")]
    public async Task<IActionResult> Autocomplete([FromQuery] string q, [FromQuery] int limit = 10)
    {
        var res = await _service.AutocompleteAsync(q, limit);
        return Ok(res);
    }
}
