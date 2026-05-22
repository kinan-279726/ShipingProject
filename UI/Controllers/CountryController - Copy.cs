using BusinessLogic.Contracts;
using BusinessLogic.Dtos;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace UI.Controllers
{
    public class CountryController : Controller
    {
        private readonly ILogger<ICountry> _logger;
        private readonly ICountry _country;

        public CountryController(ILogger<ICountry> logger , ICountry country)
        {
             _logger = logger;
            _country = country;
        }

        public IActionResult Add(CountryDto opj)
        {
            opj.CountryArabicName = "testlogin";
            opj.CountryEnglishName = "testloig";
            if (ModelState.IsValid)
            {
                _country.Add(opj);
                
            }

            return View(ModelState.ErrorCount);
        }

        public IActionResult Delet(Guid id)
        {
            if (ModelState.IsValid)
            {
                _country.Delete(id);
            }
            return View(ModelState.ErrorCount);
        }

        public IActionResult Get()
        {
            var opj = _country.Get();
            return View(opj);
        }

        public IActionResult Get(Guid id)
        {
            var opj = _country.Get(id);
            return View(opj);
        } 
    }
}
