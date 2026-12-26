using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AutoMapper;
using ECommerce.Application.AppServices.Contracts;
using ECommerce.Application.Common;
using ECommerce.Application.DTOs.Orders;
using ECommerce.Application.Specifications;
using ECommerce.Domain.Entities.Contracts;
using ECommerce.Domain.Entities.Orders;
using ECommerce.Domain.Entities.Products;

namespace ECommerce.Application.AppServices.Services
{
    public class OrderService : IOrderService
    {
        private readonly IBasketRepository _basketRepository;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        public OrderService(IBasketRepository basketRepository, IUnitOfWork unitOfWork, IMapper mapper)
        {
            _basketRepository = basketRepository;
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }
        public async Task<Result<OrderToReturnDto>> CreateOrderAsync(OrderDto orderDto, string email, CancellationToken ct)
        {
            var basket = await _basketRepository.GetBasketAsync(orderDto.BasketId, ct);
            if (basket == null)
            {
                return Error.NotFound(
                    "Basket.NotFound",
                    $"Basket With Id : {orderDto.BasketId} Is Not Found");
            }

            if (basket.Items.Count == 0)
            {
                return Error.Validation(
                    "Basket.Empty",
                    $"Basket With Id : {orderDto.BasketId} Is Empty");
            }

            var orderItem = new List<OrderItem>(basket.Items.Count);
            var productIds = basket.Items.Select(i => i.Id).ToHashSet();
            var products = await _unitOfWork.GetRepository<Product,int>()
                                            .GetAllAsync(new ProductWithSpecification(productIds), ct);
            var productDict = products.ToDictionary(p => p.Id);

            foreach (var item in basket.Items)
            {
                if (!productDict.TryGetValue(item.Id, out var product))
                {
                    return Error.NotFound(
                        "Product.NotFound",
                        $"Product With Id : {item.Id} Is Not Found");
                }

                orderItem.Add(new OrderItem
                {
                    ItemOrdered = new ProductItemOrder
                    {
                        ProductId = product.Id,
                        ProductName = product.Name,
                        PictureUrl = product.PictureUrl
                    },
                    Price = product.Price,
                    Quantity = item.Quantity
                });
            }

            var orderAddress = _mapper.Map<OrderAddress>(orderDto.ShipToAddress);
            var deliveryMethod = await _unitOfWork.GetRepository<DeliveryMethod,int>()
                                                .GetByIdAsync(orderDto.DeliveryMethodId, ct);
            if (deliveryMethod == null)
            {
                return Error.NotFound(
                    "DeliveryMethod.NotFound",
                    $"Delivery Method With Id : {orderDto.DeliveryMethodId} Is Not Found");
            }
            var subTotal = orderItem.Sum(i => i.Price * i.Quantity);
            var order = new Order(email, orderAddress, orderItem, deliveryMethod, subTotal);
            _unitOfWork.GetRepository<Order,Guid>().Add(order);
            var result = await _unitOfWork.SaveChangesAsync(ct);
            if (result <= 0)
            {
                return Error.Failure(
                    "Order.CreationFailed",
                    $"Failed To Create Order For Basket With Id : {orderDto.BasketId}");
            }
            else
            {
                await _basketRepository.DeleteBasketAsync(orderDto.BasketId, ct);
                return _mapper.Map<OrderToReturnDto>(order);
            }
            
        }

        public async Task<Result<IReadOnlyList<DeliveryMethodDto>>> GetDeliveryMethodsAsync(CancellationToken ct)
        {
            var deliveryMethods = await _unitOfWork.GetRepository<DeliveryMethod,int>()
                .GetAllAsync(ct);
            if (deliveryMethods.Any())
            {
             return Result<IReadOnlyList<DeliveryMethodDto>>.Ok(
                    _mapper.Map<IReadOnlyList<DeliveryMethodDto>>(deliveryMethods));   
            }
            else
            {
                return Error.NotFound(
                    "DeliveryMethods.NotFound",
                    $"No Delivery Methods Found");
            }
        }

        public async Task<Result<OrderToReturnDto>> GetOrderByIdAndEmailForUserAsync(Guid id, string email, CancellationToken ct)
        {
            var order = await _unitOfWork.GetRepository<Order,Guid>()
                .GetByIdAsync(id, new OrderSpecification(id, email), ct);
            if (order == null)
            {
                return Error.NotFound(
                    "Order.NotFound",
                    $"Order With Id : {id} Is Not Found");
            }

            return _mapper.Map<OrderToReturnDto>(order);
        }

        public async Task<Result<IReadOnlyList<OrderToReturnDto>>> GetOrdersForUserAsync(string email, CancellationToken ct)
        {
            var orders = await _unitOfWork.GetRepository<Order,Guid>()
                .GetAllAsync(new OrderSpecification(email), ct);

            if (orders.Any())
            {
                return Result<IReadOnlyList<OrderToReturnDto>>.Ok(
                    _mapper.Map<IReadOnlyList<OrderToReturnDto>>(orders));
            }
            else
            {
                return Error.NotFound(
                    "Orders.NotFound",
                    $"No Orders Found For User With Email : {email}");
            }
        }
    }
}