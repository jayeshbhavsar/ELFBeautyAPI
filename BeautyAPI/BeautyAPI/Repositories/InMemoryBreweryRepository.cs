using BeautyAPI.DTOs;
using BeautyAPI.Interfaces;
using System.Collections.Concurrent;

namespace BeautyAPI.Repositories
{
    public class InMemoryBreweryRepository : IBreweryRepository
    {
        private readonly ConcurrentDictionary<string, BreweryDto> _store = new();


        public Task<IEnumerable<BreweryDto>> GetAllAsync()
        {
            return Task.FromResult(_store.Values.AsEnumerable());
        }


        public Task SetAllAsync(IEnumerable<BreweryDto> items)
        {
            _store.Clear();
            foreach (var it in items)
                _store.TryAdd(it.Id ?? Guid.NewGuid().ToString(), it);
            return Task.CompletedTask;
        }
    }
}
