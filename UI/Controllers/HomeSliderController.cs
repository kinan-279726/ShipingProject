using BusinessLogic.Contracts;
using BusinessLogic.Dtos;
using Microsoft.AspNetCore.Mvc;

namespace UI.Controllers
{
    public class HomeSliderController : Controller
    {
        private readonly ILogger<IHomeSlider> _logger;
        private readonly IHomeSlider _homeSlider;

        public HomeSliderController(ILogger<IHomeSlider> logger, IHomeSlider homeSlider)
        {
            _logger = logger;
            _homeSlider = homeSlider;
        }

        public IActionResult Add(HomeSliderDto opj)
        {
            if (ModelState.IsValid)
            {
                _homeSlider.Add(opj);

            }

            return View(ModelState.ErrorCount);
        }

        public IActionResult Delet(Guid id)
        {
            if (ModelState.IsValid)
            {
                _homeSlider.Delete(id);
            }
            return View(ModelState.ErrorCount);
        }

        public IActionResult Get()
        {
            var opj = _homeSlider.Get();
            return View(opj);
        }

        public IActionResult Get(Guid id)
        {
            var opj = _homeSlider.Get(id);
            return View(opj);
        }
    }
}
