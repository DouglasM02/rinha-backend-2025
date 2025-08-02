using AppRinhaWorker._1___Application.Interfaces.Repositories;
using AppRinhaWorker._1___Application.Interfaces.Services;
using AppRinhaWorker._2___Domain.Entities;
using AppRinhaWorker._4___CrossCutting.Settings;
using Microsoft.Extensions.Options;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Transactions;

namespace AppRinhaWorker._1___Application.Services
{
    public class PaymentService : IPaymentService
    {
        private readonly IHttpRequestService _httpRequestService;
        private readonly IPaymentRepository _paymentRepository;
        private readonly PaymentProcessorSettings _processorSettings;
        private readonly ILogger<PaymentService> _logger;
        public PaymentService(IHttpRequestService httpRequestService, IOptions<PaymentProcessorSettings> options, IPaymentRepository paymentRepository, ILogger<PaymentService> logger)
        {
            _httpRequestService = httpRequestService;
            _processorSettings = options.Value;
            _paymentRepository = paymentRepository;
            _logger = logger;
        }

        public async Task Execute()
        {
            try
            {
                _logger.LogInformation("Worker Entered in Execute");
                await ProcessPayment();
            }
            catch (Exception ex) 
            {
                _logger.LogInformation(ex.Message);
            }

        }

        private async Task ProcessPayment()
        {

            await _paymentRepository.GetPaymentLocked( async (payment, connection, transaction) =>
            {
                payment.RequestedAt = DateTime.UtcNow;

                int retrys = 0;
                int maxRetrys = 3;

                while (retrys < maxRetrys)
                {
                    _logger.LogInformation("Try default service-health");

                    var defaultResponse = await SetPaymentProcess(_processorSettings.DefaultBaseUrl, payment);

                    if (defaultResponse)
                    {
                        _logger.LogInformation("Default success");
                        payment.Provider = _2___Domain.Enums.ProviderEnum.DEFAULT;
                        break;
                    }

                    _logger.LogInformation("Try fallback service-health");

                    var fallBackResponse = await SetPaymentProcess(_processorSettings.FallbackBaseUrl, payment);

                    if (fallBackResponse)
                    {
                        _logger.LogInformation("Fallback success");
                        payment.Provider = _2___Domain.Enums.ProviderEnum.FALLBACK;
                        break;
                    }

                    retrys++;

                }

                if (payment.Provider == _2___Domain.Enums.ProviderEnum.PROCESSING || payment.RequestedAt is null)
                {
                    _logger.LogInformation("provider processing or requested_at null");
                    return null;
                }

                await _paymentRepository.UpdatePaymentProviderAndRequestedAt(payment.CorrelationId, payment.Provider, payment.RequestedAt.GetValueOrDefault());
                _logger.LogInformation("update provider done");
                _logger.LogInformation("Payment: " + payment.ToString());
                return payment;

            });

        }

        private async Task<bool> SetPaymentProcess(string baseUrl, Payment payment)
        {
            var insertPaymentUrl = $"{baseUrl}/payments";

            var response = await _httpRequestService.PostAsync(insertPaymentUrl, payment);
            if (response is not null && response.IsSuccessStatusCode)
            {
                return true;
            }

            return false;
        }

    }
}
