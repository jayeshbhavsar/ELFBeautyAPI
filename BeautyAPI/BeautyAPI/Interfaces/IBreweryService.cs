using BeautyAPI.DTOs;

namespace BeautyAPI.Interfaces
{
    public interface IBreweryService
    {
        Task<IEnumerable<BreweryDto>> GetBreweriesAsync(string? search = null);
        Task<IEnumerable<string>> AutocompleteAsync(string q, int limit = 10);
    }
}
