using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using ECommerce.Application.AppServices.Contracts;
using ECommerce.Application.AppServices.Contracts.Baskets;
using Microsoft.AspNetCore.Mvc;

namespace ECommerce.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class BasketController : ApiBaseController
    {
        private readonly IBasketService _basketService;
        
        public BasketController(IBasketService basketService)
        {
            _basketService = basketService;
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<BasketDto?>> GetBasket(string id, CancellationToken ct = default)
        {
            var result = await _basketService.GetBasketAsync(id, ct);
            if (result.IsFailure)
            {
                return NotFound();
            }

            return Ok(result.Value);
        }

    }
}