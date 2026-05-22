using BusinessLogic.Contracts;
using BusinessLogic.Dtos;
using Microsoft.AspNetCore.Mvc;

namespace UI.Controllers
{
    public class UserubscriptionController : Controller
    {
        private readonly ILogger<IUserSubscription> _logger;
        private readonly IUserSubscription _Userubscription;

        public UserubscriptionController(ILogger<IUserSubscription> logger, IUserSubscription Userubscription)
        {
            _logger = logger;
            _Userubscription = Userubscription;
        }

        public IActionResult Add(UserSubscriptionDto opj)
        {
            if (ModelState.IsValid)
            {
                _Userubscription.Add(opj);

            }

            return View(ModelState.ErrorCount);
        }

        public IActionResult Delet(Guid id)
        {
            if (ModelState.IsValid)
            {
                _Userubscription.Delete(id);
            }
            return View(ModelState.ErrorCount);
        }

        public IActionResult Get()
        {
            var opj = _Userubscription.Get();
            return View(opj);
        }

        public IActionResult Get(Guid id)
        {
            var opj = _Userubscription.Get(id);
            return View(opj);
        }
    }
}
