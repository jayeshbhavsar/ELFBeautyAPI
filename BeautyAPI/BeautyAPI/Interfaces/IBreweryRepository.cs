using BeautyAPI.DTOs;

namespace BeautyAPI.Interfaces
{
    public interface IBreweryRepository
    {
        Task<IEnumerable<BreweryDto>> GetAllAsync();
        Task SetAllAsync(IEnumerable<BreweryDto> items);
    }
}
