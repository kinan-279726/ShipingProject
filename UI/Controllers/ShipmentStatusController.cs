using BusinessLogic.Contracts;
using BusinessLogic.Dtos;
using Microsoft.AspNetCore.Mvc;

namespace UI.Controllers
{
    public class ShipmentStatusController : Controller
    {
        private readonly ILogger<IShipmentStatus> _logger;
        private readonly IShipmentStatus _shipmentStatus;

        public ShipmentStatusController(ILogger<IShipmentStatus> logger, IShipmentStatus shipmentStatus)
        {
            _logger = logger;
            _shipmentStatus = shipmentStatus;
        }

        public IActionResult Add(ShipmentStatusDto opj)
        {
            if (ModelState.IsValid)
            {
                _shipmentStatus.Add(opj);

            }

            return View(ModelState.ErrorCount);
        }

        public IActionResult Delet(Guid id)
        {
            if (ModelState.IsValid)
            {
                _shipmentStatus.Delete(id);
            }
            return View(ModelState.ErrorCount);
        }

        public IActionResult Get()
        {
            var opj = _shipmentStatus.Get();
            return View(opj);
        }

        public IActionResult Get(Guid id)
        {
            var opj = _shipmentStatus.Get(id);
            return View(opj);
        }
    }
}
