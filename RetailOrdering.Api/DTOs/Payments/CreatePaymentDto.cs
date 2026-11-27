
using System.ComponentModel.DataAnnotations;

namespace RetailOrdering.Api.DTOs.Payments
{
    public class CreatePaymentDto
    {
        [Required]
        public int OrderId { get; set; }

        [Required]
        [MaxLength(30)]
        public string PaymentMethod { get; set; } = string.Empty;
    }
}
