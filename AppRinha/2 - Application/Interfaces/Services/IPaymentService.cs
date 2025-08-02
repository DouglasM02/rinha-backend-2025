using AppRinha._2___Application.DTOs.Request;
using AppRinha._2___Application.DTOs.Response;

namespace AppRinha._2___Application.Interfaces.Services
{
    public interface IPaymentService
    {
        Task<PaymentSummaryResponse> GetSummary(DateTime? from, DateTime? to);
        Task InsertAsync(PaymentRequest paymentRequest);
        Task ProcessPayment(PaymentRequest paymentRequest);
    }
}
