using AppRinha._3___Domain.Enums;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AppRinha._3___Domain.Entities
{
    [Table("payments")]
    public class Payment
    {
        [Key]
        [Column("correlation_id")]
        public string CorrelationId { get; set; }
        [Column("amount")]
        public decimal Amount { get; set; }
        [Column("requested_at")]
        public DateTime RequestedAt { get; set; }
        [Column("provider")]
        public ProviderEnum Provider { get; set; }
    }
}
