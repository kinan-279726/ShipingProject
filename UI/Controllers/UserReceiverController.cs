using BusinessLogic.Contracts;
using BusinessLogic.Dtos;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace UI.Controllers
{
    public class UserReceiverController : Controller
    {
        private readonly ILogger<IUsersReceiver> _logger;
        private readonly IUsersReceiver _userReceiver;

        public UserReceiverController(ILogger<IUsersReceiver> logger, IUsersReceiver userReceiver)
        {
            _logger = logger;
            _userReceiver = userReceiver;
        }

        public IActionResult Add(UsersReceiverDto opj)
        {
            if (ModelState.IsValid)
            {
                _userReceiver.Add(opj);

            }

            return View(ModelState.ErrorCount);
        }

        public IActionResult Delet(Guid id)
        {
            if (ModelState.IsValid)
            {
                _userReceiver.Delete(id);
            }
            return View(ModelState.ErrorCount);
        }

        public IActionResult Get()
        {
            var opj = _userReceiver.Get();
            return View(opj);
        }

        public IActionResult Get(Guid id)
        {
            var opj = _userReceiver.Get(id);
            return View(opj);
        }
    }
}
