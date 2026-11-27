
using RetailOrdering.Api.DTOs.Orders;
using RetailOrdering.Api.Models;
using RetailOrdering.Api.Repositories.Interfaces;
using RetailOrdering.Api.Services.Interfaces;

namespace RetailOrdering.Api.Services.Implementations
{
    public class CheckoutService : ICheckoutService
    {
        private readonly ICartRepository _cartRepository;
        private readonly IAddressRepository _addressRepository;
        private readonly IOrderRepository _orderRepository;

        public CheckoutService(
            ICartRepository cartRepository,
            IAddressRepository addressRepository,
            IOrderRepository orderRepository)
        {
            _cartRepository = cartRepository;
            _addressRepository = addressRepository;
            _orderRepository = orderRepository;
        }

        public async Task<OrderResponseDto> CheckoutAsync(int userId, int addressId)
        {
            var address = await _addressRepository.GetByIdAsync(addressId, userId);

            if (address == null)
                throw new InvalidOperationException("Address not found.");

            var cart = await _cartRepository.GetByUserIdAsync(userId);

            if (cart == null || !cart.CartItems.Any())
                throw new InvalidOperationException("Cart is empty.");

            var orderItems = cart.CartItems.Select(item => new OrderItem
            {
                ProductId = item.ProductId,
                ProductName = "Product",
                Quantity = item.Quantity,
                UnitPrice = item.UnitPrice,
                SubTotal = item.Quantity * item.UnitPrice
            }).ToList();

            var subTotal = orderItems.Sum(item => item.SubTotal);
            const decimal shippingCharge = 0;

            var order = new Order
            {
                UserId = userId,
                AddressId = addressId,
                OrderNumber = $"ORD-{Guid.NewGuid():N}"[..16].ToUpper(),
                SubTotal = subTotal,
                ShippingCharge = shippingCharge,
                TotalAmount = subTotal + shippingCharge,
                OrderStatus = "Pending",
                OrderDate = DateTime.UtcNow,
                OrderItems = orderItems
            };

            await _orderRepository.AddAsync(order);
            await _orderRepository.SaveChangesAsync();

            foreach (var item in cart.CartItems.ToList())
            {
                _cartRepository.RemoveCartItem(item);
            }

            await _cartRepository.SaveChangesAsync();

            return new OrderResponseDto
            {
                Id = order.Id,
                OrderNumber = order.OrderNumber,
                SubTotal = order.SubTotal,
                ShippingCharge = order.ShippingCharge,
                TotalAmount = order.TotalAmount,
                OrderStatus = order.OrderStatus,
                OrderDate = order.OrderDate,
                Items = orderItems.Select(i => new OrderItemResponseDto
                {
                    ProductId = i.ProductId,
                    ProductName = i.ProductName,
                    Quantity = i.Quantity,
                    UnitPrice = i.UnitPrice,
                    SubTotal = i.SubTotal
                }).ToList()
            };
        }
    }
}
