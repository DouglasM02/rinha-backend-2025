using AppRinha._2___Application.DTOs.Response;
using AppRinha._3___Domain.Entities;
using AppRinha._3___Domain.Enums;
using System.Data;

namespace AppRinha._2___Application.Interfaces.Repositories
{
    public interface IPaymentRepository
    {
        Task<PaymentSummaryResponse> GetSummary(DateTime? from, DateTime? to);
        Task InsertAsync(Payment payment);
    }
}
