using BusinessLogic.Contracts;
using BusinessLogic.Dtos;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace UI.Controllers
{
    public class CityController : Controller
    {
        private readonly ILogger<ICity> _logger;
        private readonly ICity _city;

        public CityController(ILogger<ICity> logger ,  ICity city)
        {
             _logger = logger;
            _city = city;
        }

        public IActionResult Add(CityDto opj)
        {
            if (ModelState.IsValid)
            {
                _city.Add(opj);
            }
            return View(ModelState.ErrorCount);
        }

        public IActionResult Delet(Guid id)
        {
            if (ModelState.IsValid)
            {
                _city.Delete(id);
            }
            return View(ModelState.ErrorCount);
        }

        public IActionResult Get()
        {
            var opj = _city.Get();
            return View(opj);
        }

        public IActionResult Get(Guid id)
        {
            var opj = _city.Get(id);
            return View(opj);
        } 
    }
}
