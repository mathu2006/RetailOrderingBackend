
using RetailOrdering.Api.DTOs.Payments;
using RetailOrdering.Api.Models;
using RetailOrdering.Api.Repositories.Interfaces;
using RetailOrdering.Api.Services.Interfaces;

namespace RetailOrdering.Api.Services.Implementations
{
    public class PaymentService : IPaymentService
    {
        private readonly IPaymentRepository _repository;

        public PaymentService(IPaymentRepository repository)
        {
            _repository = repository;
        }

        public async Task<PaymentResponseDto?> GetByOrderIdAsync(int orderId)
        {
            var payment = await _repository.GetByOrderIdAsync(orderId);

            if (payment == null) return null;

            return MapPayment(payment);
        }

        public async Task<PaymentResponseDto> CreateAsync(CreatePaymentDto dto)
        {
            var existing = await _repository.GetByOrderIdAsync(dto.OrderId);

            if (existing != null)
                throw new InvalidOperationException("Payment already exists for this order.");

            var payment = new Payment
            {
                OrderId = dto.OrderId,
                Amount = 0,
                PaymentMethod = dto.PaymentMethod,
                PaymentStatus = "Pending",
                PaymentDate = DateTime.UtcNow
            };

            await _repository.AddAsync(payment);
            await _repository.SaveChangesAsync();

            return MapPayment(payment);
        }

        private static PaymentResponseDto MapPayment(Payment payment)
        {
            return new PaymentResponseDto
            {
                Id = payment.Id,
                OrderId = payment.OrderId,
                Amount = payment.Amount,
                PaymentMethod = payment.PaymentMethod,
                PaymentStatus = payment.PaymentStatus,
                TransactionId = payment.TransactionId,
                PaymentDate = payment.PaymentDate
            };
        }
    }
}
