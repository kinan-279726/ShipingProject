using BusinessLogic.Contracts;
using BusinessLogic.Dtos;
using Microsoft.AspNetCore.Mvc;

namespace UI.Controllers
{
    public class SettingController : Controller
    {
        private readonly ILogger<ISetting> _logger;
        private readonly ISetting _Setting;

        public SettingController(ILogger<ISetting> logger, ISetting Setting)
        {
            _logger = logger;
            _Setting = Setting;
        }

        public IActionResult Add(SettingDto opj)
        {
            if (ModelState.IsValid)
            {
                _Setting.Add(opj);

            }

            return View(ModelState.ErrorCount);
        }

        public IActionResult Delet(Guid id)
        {
            if (ModelState.IsValid)
            {
                _Setting.Delete(id);
            }
            return View(ModelState.ErrorCount);
        }

        public IActionResult Get()
        {
            var opj = _Setting.Get();
            return View(opj);
        }

        public IActionResult Get(Guid id)
        {
            var opj = _Setting.Get(id);
            return View(opj);
        }
    }
}
