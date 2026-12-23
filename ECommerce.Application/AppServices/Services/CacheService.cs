using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using System.Threading.Tasks;
using ECommerce.Application.AppServices.Contracts;
using ECommerce.Domain.Entities.Contracts;

namespace ECommerce.Application.AppServices.Services
{
    public class CacheService : ICacheService
    {
        private readonly ICacheRepository _cacheRepository;
        public CacheService(ICacheRepository cacheRepository)
        {
            _cacheRepository = cacheRepository;
        }
        public Task<string?> GetDataAsync(string cachekey)
        => _cacheRepository.GetAsync(cachekey);

        public async Task SetDataAsync(string cachekey, object cacheValue, TimeSpan? ttl = null)
        {
            var jsonVal = JsonSerializer.Serialize(cacheValue, new JsonSerializerOptions { PropertyNamingPolicy = JsonNamingPolicy.CamelCase });
            await _cacheRepository.SetAsync(cachekey,jsonVal,ttl);
        }
    }
}