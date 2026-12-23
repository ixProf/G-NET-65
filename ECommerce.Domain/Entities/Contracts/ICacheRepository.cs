using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ECommerce.Domain.Entities.Contracts
{
    public interface ICacheRepository
    {
        Task<string?> GetAsync (string cachekey, CancellationToken ct = default);
        Task SetAsync(string cachekey, string cachevalue, TimeSpan? ttl = null, CancellationToken ct = default);
    }
}