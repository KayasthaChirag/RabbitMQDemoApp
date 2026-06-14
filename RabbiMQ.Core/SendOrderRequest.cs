using System.ComponentModel.DataAnnotations;

namespace RabbiMQ.Core
{
    public class SendOrderRequest
    {
        [Required]
        [StringLength(100, MinimumLength = 2)]
        public string CustomerName { get; set; } = string.Empty;

        [Required]
        [Range(0.01, 100000.00)]
        public decimal Amount { get; set; }
    }
}
