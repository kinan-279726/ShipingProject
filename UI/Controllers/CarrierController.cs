using BusinessLogic.Contracts;
using BusinessLogic.Dtos;
using Microsoft.AspNetCore.Mvc;

namespace UI.Controllers
{
    public class CarrierController : Controller
    {
        private readonly ILogger<ICarrier> _logger;
        private readonly ICarrier _carrier;

        public CarrierController(ILogger<ICarrier> logger, ICarrier carrier)
        {
            _logger = logger;
            _carrier = carrier;
        }

        public IActionResult Add(CarrierDto opj)
        {
            if (ModelState.IsValid)
            {
                _carrier.Add(opj);

            }

            return View(ModelState.ErrorCount);
        }

        public IActionResult Delet(Guid id)
        {
            if (ModelState.IsValid)
            {
                _carrier.Delete(id);
            }
            return View(ModelState.ErrorCount);
        }

        public IActionResult Get()
        {
            var opj = _carrier.Get();
            return View(opj);
        }

        public IActionResult Get(Guid id)
        {
            var opj = _carrier.Get(id);
            return View(opj);
        }
    }
}
