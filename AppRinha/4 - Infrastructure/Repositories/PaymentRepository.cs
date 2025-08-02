using AppRinha._2___Application.DTOs.Response;
using AppRinha._2___Application.Interfaces.Repositories;
using AppRinha._3___Domain.Entities;
using AppRinha._3___Domain.Enums;
using Dapper;
using System.Data;
using System.Data.Common;

namespace AppRinha._4___Infrastructure.Repositories
{
    public class PaymentRepository : IPaymentRepository
    {
        private readonly IDbConnection _dbConnection;
        private readonly ILogger<PaymentRepository> _logger;
        public PaymentRepository(IDbConnection dbConnection, ILogger<PaymentRepository> logger)
        {
            _dbConnection = dbConnection;
            _logger = logger;
        }

        public async Task<PaymentSummaryResponse> GetSummary(DateTime? from, DateTime? to)
        {
            _logger.LogInformation("Inicio da consulta de summary");
            var sql = @"
                        SELECT
                            COUNT(*) FILTER (WHERE provider = '1') AS CountDefault,
                            SUM(COALESCE(amount, 0)) FILTER (WHERE provider = '1') AS SumDefault,
                            COUNT(*) FILTER (WHERE provider = '2') AS CountFallback,
                            SUM(COALESCE(amount, 0)) FILTER (WHERE provider = '2') AS SumFallback
                        FROM
                            payments
                        WHERE
                            requested_at >= COALESCE(CAST(@from AS timestamp), '0001-01-01'::timestamp)
                            AND requested_at <= COALESCE(CAST(@to AS timestamp), '9999-12-31'::timestamp);
";

            var result = await _dbConnection.QueryFirstAsync<PaymentSummaryDTO>(sql, new
            {
                from,
                to
            });

            _logger.LogInformation(result.ToString());

            return new PaymentSummaryResponse
            {
                Default = new ProviderResponse
                {
                    TotalAmount = result.SumDefault,
                    TotalRequests = result.CountDefault
                },
                Fallback = new ProviderResponse
                {
                    TotalRequests = result.CountFallback,
                    TotalAmount = result.SumFallback
                }
            };
        }

        public async Task InsertAsync(Payment payment)
        {
            const string query = @"
            INSERT INTO payments (correlation_id, amount, requested_at, provider)
            VALUES (@CorrelationId, @Amount,@RequestedAt,@Provider);
        ";

            await _dbConnection.ExecuteAsync(query, payment);
        }

    }
}
