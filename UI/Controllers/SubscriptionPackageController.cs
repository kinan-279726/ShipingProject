using BusinessLogic.Contracts;
using BusinessLogic.Dtos;
using Microsoft.AspNetCore.Mvc;

namespace UI.Controllers
{
    public class SubscriptionPackageController : Controller
    {
        private readonly ILogger<ISubscriptionPackages> _logger;
        private readonly ISubscriptionPackages _subscriptionPackages;

        public SubscriptionPackageController(ILogger<ISubscriptionPackages> logger, ISubscriptionPackages subscriptionPackages)
        {
            _logger = logger;
            _subscriptionPackages = subscriptionPackages;
        }

        public IActionResult Add(SubscriptionPackageDto opj)
        {
            if (ModelState.IsValid)
            {
                _subscriptionPackages.Add(opj);

            }

            return View(ModelState.ErrorCount);
        }

        public IActionResult Delet(Guid id)
        {
            if (ModelState.IsValid)
            {
                _subscriptionPackages.Delete(id);
            }
            return View(ModelState.ErrorCount);
        }

        public IActionResult Get()
        {
            var opj = _subscriptionPackages.Get();
            return View(opj);
        }

        public IActionResult Get(Guid id)
        {
            var opj = _subscriptionPackages.Get(id);
            return View(opj);
        }
    }
}
