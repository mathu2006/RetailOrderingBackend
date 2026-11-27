
using RetailOrdering.Api.DTOs.Payments;

namespace RetailOrdering.Api.Services.Interfaces
{
    public interface IPaymentService
    {
        Task<PaymentResponseDto?> GetByOrderIdAsync(int orderId);
        Task<PaymentResponseDto> CreateAsync(CreatePaymentDto dto);
    }
}
