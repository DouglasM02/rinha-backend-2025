using AppRinhaWorker._2___Domain.Entities;
using AppRinhaWorker._2___Domain.Enums;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AppRinhaWorker._1___Application.Interfaces.Repositories
{
    public interface IPaymentRepository
    {
        Task GetPaymentLocked(Func<Payment, IDbConnection, IDbTransaction, Task<Payment>> handlePayment);
        Task InsertAsync(Payment payment);
        Task<bool> UpdatePaymentProviderAndRequestedAt(string correlationId, ProviderEnum provider, DateTime requestedAt);
    }
}
