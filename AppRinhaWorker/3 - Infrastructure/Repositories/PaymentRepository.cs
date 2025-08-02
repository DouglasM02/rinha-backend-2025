using AppRinhaWorker._1___Application.Interfaces.Repositories;
using AppRinhaWorker._2___Domain.Entities;
using AppRinhaWorker._2___Domain.Enums;
using Dapper;
using Npgsql;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AppRinhaWorker._3___Infrastructure.Repositories
{
    public class PaymentRepository : IPaymentRepository
    {
        private readonly IDbConnection _dbConnection;
        private readonly ILogger<PaymentRepository> _logger;

        public PaymentRepository(IDbConnection dbConnection, IConfiguration configuration, ILogger<PaymentRepository> logger)
        {
            _dbConnection = dbConnection;
            _logger = logger;
        }

        public async Task InsertAsync(Payment payment)
        {
            const string query = @"
            INSERT INTO 
                    payments (correlation_id, amount, requested_at, provider)
            VALUES 
                    (@CorrelationId, @Amount,@RequestedAt,@Provider);
        ";

            await _dbConnection.ExecuteAsync(query, payment);
        }

        public async Task GetPaymentLocked(Func<Payment, IDbConnection, IDbTransaction,Task<Payment>> handlePayment)
        {
            if (_dbConnection.State != ConnectionState.Open)
                await ((DbConnection)_dbConnection).OpenAsync();

            using var transaction = _dbConnection.BeginTransaction();

            const string query = @"
                SELECT 
                      correlation_id AS CorrelationId, amount AS Amount, requested_at AS RequestedAt, provider AS Provider 
                FROM 
                      payments
                WHERE
                      provider = '0'
                ORDER BY requested_at ASC
                LIMIT 1
                FOR UPDATE SKIP LOCKED;
            ";

            var payment = await _dbConnection.QueryFirstOrDefaultAsync<Payment>(query);
           
            if (payment is null)
            {
                transaction.Commit();
                return;
            }

            _logger.LogInformation("PaymentId at repository: " + payment.CorrelationId);

            try
            {
                var response = await handlePayment(payment, _dbConnection, transaction);

                if(response is null || response.RequestedAt is null || response.Provider == ProviderEnum.PROCESSING)
                {
                    transaction.Rollback();
                }
                else
                {
                    transaction.Commit();
                }
            }
            catch (Exception ex) {
                transaction.Rollback();
            }


        }

        public async Task<bool> UpdatePaymentProviderAndRequestedAt(string correlationId, ProviderEnum provider, DateTime requestedAt)
        {
            const string query = @"
                UPDATE payments 
                SET provider = @provider,
                    requested_at = @requestedAt
                WHERE
                      correlation_id = @correlationId;
            ";
            var response = await _dbConnection.ExecuteAsync(query, new { correlationId, provider, requestedAt });
            return response > 0 ? true : false;
        }

    }
}
