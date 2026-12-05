
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Stripe;
using Talabat.APIs.Errors;
using Talabat.Core.Entities;
using Talabat.Core.Entities.Order_Aggregate;
using Talabat.Core.Services.Contract;

namespace Talabat.APIs.Controllers
{
    public class PaymentsController : BaseApiController
    {
        private readonly IPaymentService _paymentService;
        private readonly ILogger<PaymentsController> _logger;
        private readonly IConfiguration _configuration;

        public PaymentsController(
            IPaymentService paymentService,
            ILogger<PaymentsController> logger,
            IConfiguration configuration)
        {
            _paymentService = paymentService;
            _logger = logger;
            _configuration = configuration;
        }

        [Authorize]
        [ProducesResponseType(typeof(CustomerBasket), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status400BadRequest)]
        [HttpPost("{basketId}")]
        public async Task<ActionResult<CustomerBasket>> CreateOrUpdatePaymentIntent(string basketId)
        {
            var basket = await _paymentService.CreateOrUpdatePaymentIntent(basketId);

            if (basket is null)
                return BadRequest(new ApiResponse(400, "An Error With Your Basket"));

            return Ok(basket);
        }

        [HttpPost("webhook")]
        public async Task<IActionResult> StripeWebhook()
        {
            var json = await new StreamReader(HttpContext.Request.Body).ReadToEndAsync();

            var webhookSecret = _configuration["StripeSettings:WebhookSecret"];

            if (string.IsNullOrEmpty(webhookSecret))
            {
                _logger.LogError("Stripe Webhook Secret is missing from configuration.");
                return StatusCode(StatusCodes.Status500InternalServerError);
            }

            Event stripeEvent;

            try
            {
                stripeEvent = EventUtility.ConstructEvent(
                    json,
                    Request.Headers["Stripe-Signature"],
                    webhookSecret
                );
            }
            catch (StripeException ex)
            {
                _logger.LogError(ex, "Invalid Stripe webhook signature.");
                return BadRequest();
            }

            switch (stripeEvent.Type)
            {
                case EventTypes.PaymentIntentSucceeded:
                    {
                        var paymentIntent = (PaymentIntent)stripeEvent.Data.Object;

                        await _paymentService.UpdatePaymentIntentToSucceededOrFailed(
                            paymentIntent.Id, true);

                        _logger.LogInformation(
                            "Payment is Succeeded: {PaymentIntentId}",
                            paymentIntent.Id);

                        break;
                    }

                case EventTypes.PaymentIntentPaymentFailed:
                    {
                        var paymentIntent = (PaymentIntent)stripeEvent.Data.Object;

                        await _paymentService.UpdatePaymentIntentToSucceededOrFailed(
                            paymentIntent.Id, false);

                        _logger.LogInformation(
                            "Payment is Failed: {PaymentIntentId}",
                            paymentIntent.Id);

                        break;
                    }

                default:
                    _logger.LogInformation(
                        "Unhandled Stripe event type: {EventType}",
                        stripeEvent.Type);
                    break;
            }

            return Ok();
        }
    }
}
