using AppRinha._2___Application.DTOs.Request;
using AppRinha._2___Application.Interfaces.Services;
using AppRinha._4___Infrastructure.Messaging;
using Microsoft.AspNetCore.Mvc;

namespace AppRinha._1___Presentation.Controllers
{
    
    [ApiController]
    [Route("payments")]
    public class PaymentsController: ControllerBase
    {
        private readonly IPaymentService _paymentService;
        private readonly ChannelQueue<PaymentRequest> _queue;
        private readonly ILogger<PaymentsController> _logger;
        public PaymentsController(IPaymentService paymentService, ChannelQueue<PaymentRequest> queue, ILogger<PaymentsController> logger)
        {
            _paymentService = paymentService;
            _queue = queue;
            _logger = logger;
        }

        [HttpPost]
        [Route("")]
        public async Task<IActionResult> Payments([FromBody]PaymentRequest request)
        {
            try
            {
                _logger.LogInformation("request enqueuement: " + request.ToString());
                await _queue.EnqueueAsync(request);
                return Ok("Request processing...");
            }
            catch (Exception ex) 
            {
                return StatusCode(500, ex.Message);
            }
        }
    }
}
