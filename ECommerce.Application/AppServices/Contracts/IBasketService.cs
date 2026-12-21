using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using ECommerce.Application.AppServices.Contracts.Baskets;
using ECommerce.Application.Common;

namespace ECommerce.Application.AppServices.Contracts
{
    public interface IBasketService
    {
        Task<Result<BasketDto?>> GetBasketAsync(string basketId, CancellationToken ct = default);
        Task<Result<BasketDto>> CreateOrUpdateBasketAsync(BasketDto basketDto, TimeSpan? timeToLive = default, CancellationToken ct = default);
        Task<Result<bool>> DeleteBasketAsync(string basketId, CancellationToken ct = default);
    }
}