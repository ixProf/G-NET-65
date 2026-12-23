using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ECommerce.Application.AppServices.Contracts
{
    public interface ICacheService
    {
        Task<string?> GetDataAsync(string cahcekey);
        Task SetDataAsync(string cachekey, object cacheValue, TimeSpan? ttl = null);
    }
}