using BusinessLogic.Contracts;
using BusinessLogic.Dtos;
using Microsoft.AspNetCore.Mvc;

namespace UI.Controllers
{
    public class ShipmentTypeController : Controller
    {
        private readonly ILogger<IShipmentType> _logger;
        private readonly IShipmentType _shipmentType;

        public ShipmentTypeController(ILogger<IShipmentType> logger, IShipmentType shipmentType)
        {
            _logger = logger;
            _shipmentType = shipmentType;
        }

        public IActionResult Add(ShipmentTypeDto opj)
        {
            if (ModelState.IsValid)
            {
                _shipmentType.Add(opj);

            }

            return View(ModelState.ErrorCount);
        }

        public IActionResult Delet(Guid id)
        {
            if (ModelState.IsValid)
            {
                _shipmentType.Delete(id);
            }
            return View(ModelState.ErrorCount);
        }

        public IActionResult Get()
        {
            var opj = _shipmentType.Get();
            return View(opj);
        }

        public IActionResult Get(Guid id)
        {
            var opj = _shipmentType.Get(id);
            return View(opj);
        }
    }
}
