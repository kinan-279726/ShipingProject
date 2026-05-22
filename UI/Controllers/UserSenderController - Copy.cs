using BusinessLogic.Contracts;
using BusinessLogic.Dtos;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace UI.Controllers
{
    public class UserSenderController : Controller
    {
        private readonly ILogger<IUsersSender> _logger;
        private readonly IUsersSender _userSender;

        public UserSenderController(ILogger<IUsersSender> logger, IUsersSender userSender)
        {
            _logger = logger;
            _userSender = userSender;
        }

        public IActionResult Add(UsersSenderDto opj)
        {
            if (ModelState.IsValid)
            {
                _userSender.Add(opj);

            }

            return View(ModelState.ErrorCount);
        }

        public IActionResult Delet(Guid id)
        {
            if (ModelState.IsValid)
            {
                _userSender.Delete(id);
            }
            return View(ModelState.ErrorCount);
        }

        public IActionResult Get()
        {
            var opj = _userSender.Get();
            return View(opj);
        }

        public IActionResult Get(Guid id)
        {
            var opj = _userSender.Get(id);
            return View(opj);
        }
    }
}
