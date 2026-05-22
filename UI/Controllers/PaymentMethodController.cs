using BusinessLogic.Contracts;
using BusinessLogic.Dtos;
using Microsoft.AspNetCore.Mvc;

namespace UI.Controllers
{
    public class PaymentMethodController : Controller
    {
        private readonly ILogger<IPaymentMethod> _logger;
        private readonly IPaymentMethod _paymentMethod;

        public PaymentMethodController(ILogger<IPaymentMethod> logger, IPaymentMethod paymentMethod)
        {
            _logger = logger;
            _paymentMethod = paymentMethod;
        }

        public IActionResult Add(PaymentMethodDto opj)
        {
            if (ModelState.IsValid)
            {
                _paymentMethod.Add(opj);

            }

            return View(ModelState.ErrorCount);
        }

        public IActionResult Delet(Guid id)
        {
            if (ModelState.IsValid)
            {
                _paymentMethod.Delete(id);
            }
            return View(ModelState.ErrorCount);
        }

        public IActionResult Get()
        {
            var opj = _paymentMethod.Get();
            return View(opj);
        }

        public IActionResult Get(Guid id)
        {
            var opj = _paymentMethod.Get(id);
            return View(opj);
        }
    }
}
