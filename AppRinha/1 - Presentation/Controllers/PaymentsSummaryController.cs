using AppRinha._2___Application.DTOs.Response;
using AppRinha._2___Application.Interfaces.Services;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace AppRinha._1___Presentation.Controllers
{
    
    [ApiController]
    [Route("payments-summary")]
    public class PaymentsSummaryController:ControllerBase
    {
        private readonly IPaymentService _paymentService;
        private readonly ILogger<PaymentsSummaryController> _logger;
        public PaymentsSummaryController(IPaymentService paymentService, ILogger<PaymentsSummaryController> logger)
        {
            _paymentService = paymentService;
            _logger = logger;
        }

        [HttpGet]
        [Route("")]
        public async Task<IActionResult> GetPaymentSummary(DateTime? from, DateTime? to)
        {
            try
            {
                var response = await _paymentService.GetSummary(from, to);
                _logger.LogInformation(response.ToString());
                return Ok(response);
            }
            catch (Exception ex) 
            {
                _logger.LogInformation(ex.Message);
                _logger.LogInformation(ex.StackTrace);
                return StatusCode(500, ex.Message);
            }
        }
    }
}
