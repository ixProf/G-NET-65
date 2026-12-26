using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using ECommerce.Application.AppServices.Contracts;
using ECommerce.Application.DTOs.Orders;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ECommerce.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class OrderController : ApiBaseController
    {
        private readonly IOrderService _orderService;
        public OrderController(IOrderService orderService)
        {
            _orderService = orderService;
        }
        // Post Create Order

        [HttpPost]
        [Authorize]
        public async Task<ActionResult<OrderToReturnDto>> CreateOrder(OrderDto orderDto, CancellationToken ct = default)
        {
            var email = GetEmailFromToken();
            var result = await _orderService.CreateOrderAsync(orderDto, email, ct);
            return ToActionResult(result);
        }
        // Get Delivery Method
        [Authorize]
        [HttpGet("deliveryMethods")]
        public async Task<ActionResult<IReadOnlyList<DeliveryMethodDto>>> GetDeliveryMethods(CancellationToken ct = default)
        {
            var result = await _orderService.GetDeliveryMethodsAsync(ct);
            return ToActionResult(result);
        }


        // Get User Orders
        [HttpGet]
        [Authorize]
        public async Task<ActionResult<IReadOnlyList<OrderToReturnDto>>> GetOrdersForUser(CancellationToken ct = default)
        {
            var email = GetEmailFromToken();
            var result = await _orderService.GetOrdersForUserAsync(email, ct);
            return ToActionResult(result);
        }
        // Get Order By Id
        [HttpGet("{id:guid}")]
        [Authorize]
        public async Task<ActionResult<OrderToReturnDto>> GetOrderById(Guid id, CancellationToken ct = default)
        {
            var email = GetEmailFromToken();
            var result = await _orderService.GetOrderByIdAndEmailForUserAsync(id, email, ct);
            return ToActionResult(result);
        }
    }
}