using AppRinhaWorker._2___Domain.Enums;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AppRinhaWorker._2___Domain.Entities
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
        public DateTime? RequestedAt { get; set; }
        [Column("provider")]
        public ProviderEnum Provider { get; set; }
    }
}
