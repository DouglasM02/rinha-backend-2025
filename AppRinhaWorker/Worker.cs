using AppRinhaWorker._1___Application.Interfaces.Services;
using AppRinhaWorker._1___Application.Services;

namespace AppRinhaWorker
{
    public class Worker : BackgroundService
    {
        private readonly ILogger<Worker> _logger;
        //private readonly IPaymentService _paymentService;
        private readonly IServiceScopeFactory _scopeFactory;

        public Worker(ILogger<Worker> logger, IPaymentService paymentService, IServiceScopeFactory scopeFactory)
        {
            _logger = logger;
            //_paymentService = paymentService;
            _scopeFactory = scopeFactory;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            _logger.LogInformation("Worker running...");
            //while (!stoppingToken.IsCancellationRequested)
            //{
            //    //await _paymentService.Execute();
            //    await Task.Delay(TimeSpan.FromMilliseconds(100), stoppingToken);
            //}

            const int concurrency = 15;
            var tasks = new List<Task>();

            for (int i = 0; i < concurrency; i++)
            {
                _logger.LogInformation("worker " + i + " reunning...");
                tasks.Add(Task.Run(async () => await WorkerLoop(stoppingToken)));
            }

            await Task.WhenAll(tasks);
        }

        private async Task WorkerLoop(CancellationToken stoppingToken)
        {
            while (!stoppingToken.IsCancellationRequested)
            {
                using var scope = _scopeFactory.CreateScope();

                var paymentService = scope.ServiceProvider.GetRequiredService<IPaymentService>();

                try
                {
                    await paymentService.Execute();
                }
                catch (Exception ex)
                {
                    _logger.LogInformation($"Erro no processamento: {ex.Message}");
                    await Task.Delay(500);
                }
            }
        }

    }
}
