using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using ECommerce.Domain.Entities.Contracts;
using StackExchange.Redis;

namespace ECommerce.Infrastructure.Repositories
{
    public class CacheRepository : ICacheRepository
    {
        private readonly IDatabase _database;
        public CacheRepository(IConnectionMultiplexer connection)
        {
            _database = connection.GetDatabase();
        }
        public async Task<string?> GetAsync(string cachekey, CancellationToken ct = default)
        {
            var value = await _database.StringGetAsync(cachekey);
            return value.IsNullOrEmpty ? null : value.ToString();
        }

        public async Task SetAsync(string cachekey, string cachevalue, TimeSpan? ttl = null , CancellationToken ct = default)
        {
            await _database.StringSetAsync(cachekey ,cachevalue , ttl ?? TimeSpan.FromDays(2) );
        }
    }
}