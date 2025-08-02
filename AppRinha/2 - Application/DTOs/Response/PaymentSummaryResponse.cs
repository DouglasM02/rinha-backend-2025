using System.Text.Json.Serialization;

namespace AppRinha._2___Application.DTOs.Response
{
    public class PaymentSummaryResponse
    {
        public ProviderResponse Default { get; set; }
        public ProviderResponse Fallback { get; set; }
    }

    public class ProviderResponse
    {
        public int TotalRequests { get; set; }
        public decimal TotalAmount { get; set; }
    }

    public class PaymentSummaryDTO
    {
        public int CountDefault { get; set; }
        public decimal SumDefault { get; set; }
        public int CountFallback { get; set; }
        public decimal SumFallback { get; set; }
    }

}
