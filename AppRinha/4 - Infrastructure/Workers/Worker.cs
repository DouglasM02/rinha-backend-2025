using AppRinha._2___Application.DTOs.Request;
using AppRinha._2___Application.Interfaces.Services;
using AppRinha._2___Application.Services;
using AppRinha._4___Infrastructure.Messaging;

namespace AppRinha._4___Infrastructure.Workers
{
    public class Worker : BackgroundService
    {
        private readonly IServiceScopeFactory _scopeFactory;
        private readonly ILogger<Worker> _logger;
        private readonly ChannelQueue<PaymentRequest> _queue;

        public Worker(ILogger<Worker> logger, IServiceScopeFactory scopeFactory, ChannelQueue<PaymentRequest> queue)
        {
            _logger = logger;
            _queue = queue;
            _scopeFactory = scopeFactory;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            _logger.LogInformation("Worker running...");

            const int concurrency = 30;
            var tasks = new List<Task>();

            for (int i = 0; i < concurrency; i++)
            {
                _logger.LogInformation("worker " + i + " processing...");
                tasks.Add(Task.Run(async () => await WorkerLoop(stoppingToken)));
            }

            await Task.WhenAll(tasks);
        }

        private async Task WorkerLoop(CancellationToken stoppingToken)
        {
            while (await _queue.WaitToReadAsync(stoppingToken))
            {
                using var scope = _scopeFactory.CreateScope();
                var paymentService = scope.ServiceProvider.GetRequiredService<IPaymentService>();

                try
                {
                    var payment = await _queue.DequeueAsync();
                    await paymentService.ProcessPayment(payment);
                }
                catch (Exception ex)
                {
                    _logger.LogInformation($"Erro no processamento: {ex.Message}");
                }
            }
        }
    }
}
