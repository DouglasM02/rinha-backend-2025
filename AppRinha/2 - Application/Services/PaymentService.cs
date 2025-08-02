using AppRinha._2___Application.DTOs.Request;
using AppRinha._2___Application.DTOs.Response;
using AppRinha._2___Application.Interfaces.Repositories;
using AppRinha._2___Application.Interfaces.Services;
using AppRinha._3___Domain.Entities;
using AppRinha._3___Domain.Enums;
using AppRinha._4___Infrastructure.Messaging;
using AppRinha._5___CrossCutting.Settings;
using Microsoft.Extensions.Options;

namespace AppRinha._2___Application.Services
{
    public class PaymentService : IPaymentService
    {
        private readonly IPaymentRepository _paymentRepository;
        private readonly IHttpRequestService _httpRequestService;
        private readonly PaymentProcessorSettings _processorSettings;
        private readonly ChannelQueue<PaymentRequest> _queue;
        private readonly ILogger<PaymentService> _logger;
        public PaymentService(IPaymentRepository paymentRepository, IHttpRequestService httpRequestService, ILogger<PaymentService> logger, IOptions<PaymentProcessorSettings> options, ChannelQueue<PaymentRequest> queue)
        {
            _paymentRepository = paymentRepository;
            _httpRequestService = httpRequestService;
            _logger = logger;
            _processorSettings = options.Value;
            _queue = queue;
        }

        public async Task<PaymentSummaryResponse> GetSummary(DateTime? from, DateTime? to)
        {
            return await _paymentRepository.GetSummary(from, to);
        }

        public async Task InsertAsync(PaymentRequest paymentRequest)
        {
            var payment = new Payment
            {
                CorrelationId = paymentRequest.CorrelationId,
                Amount = paymentRequest.Amount,
                Provider = _3___Domain.Enums.ProviderEnum.PROCESSING
            };

            await _paymentRepository.InsertAsync(payment);

        }

        public async Task ProcessPayment(PaymentRequest paymentRequest)
        {
            try
            {
                _logger.LogInformation("request dequeuement: " + paymentRequest.ToString());
                var payment = new Payment
                {
                    Amount = paymentRequest.Amount,
                    CorrelationId = paymentRequest.CorrelationId,
                    Provider = ProviderEnum.PROCESSING,
                    RequestedAt = DateTime.UtcNow
                };

                int retrys = 0;
                int maxRetrys = 3;

                while (retrys < maxRetrys)
                {
                    _logger.LogInformation("Try default service");

                    var defaultResponse = await SetPaymentProcess(_processorSettings.DefaultBaseUrl, payment);

                    if (defaultResponse)
                    {
                        _logger.LogInformation("Default service success");
                        payment.Provider = ProviderEnum.DEFAULT;
                        await _paymentRepository.InsertAsync(payment);
                        break;
                    }

                    _logger.LogInformation("Try fallback service");

                    var fallBackResponse = await SetPaymentProcess(_processorSettings.FallbackBaseUrl, payment);

                    if (fallBackResponse)
                    {
                        _logger.LogInformation("Fallback service success");
                        payment.Provider = ProviderEnum.FALLBACK;
                        await _paymentRepository.InsertAsync(payment);
                        break;
                    }

                    retrys++;

                }

                if (payment.Provider == ProviderEnum.PROCESSING)
                {
                    _logger.LogInformation("enqueueing: " + paymentRequest.ToString());
                    await _queue.EnqueueAsync(paymentRequest);
                }
            }
            catch (Exception ex) {
                _logger.LogInformation("enqueueing: " + paymentRequest.ToString());
                await _queue.EnqueueAsync(paymentRequest);
            }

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
