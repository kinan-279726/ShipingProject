using BusinessLogic.Contracts;
using BusinessLogic.Dtos;
using Microsoft.AspNetCore.Mvc;

namespace UI.Controllers
{
    public class ShipmentController : Controller
    {
        private readonly ILogger<IShipment> _logger;
        private readonly IShipment _shipment;

        public ShipmentController(ILogger<IShipment> logger, IShipment shipment)
        {
            _logger = logger;
            _shipment = shipment;
        }

        public IActionResult Add(ShipmentDto opj)
        {
            if (ModelState.IsValid)
            {
                _shipment.Add(opj);

            }

            return View(ModelState.ErrorCount);
        }

        public IActionResult Delet(Guid id)
        {
            if (ModelState.IsValid)
            {
                _shipment.Delete(id);
            }
            return View(ModelState.ErrorCount);
        }

        public IActionResult Get()
        {
            var opj = _shipment.Get();
            return View(opj);
        }

        public IActionResult Get(Guid id)
        {
            var opj = _shipment.Get(id);
            return View(opj);
        }
    }
}
