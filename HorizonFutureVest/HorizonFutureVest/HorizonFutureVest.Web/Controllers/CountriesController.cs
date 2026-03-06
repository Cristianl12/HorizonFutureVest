using Microsoft.AspNetCore.Mvc;
using HorizonFutureVest.Application.DTOs;
using HorizonFutureVest.Infrastructure.Services;



namespace HorizonFutureVest.Web.Controllers
{
    public class CountriesController : Controller
    {
        private readonly CountryService _countryService;

        public CountriesController(CountryService countryService)
        {
            _countryService = countryService;
        }

        public async Task<IActionResult> Index()
        {
            var countries = await _countryService.GetAllAsync();
            return View(countries);
        }

        public IActionResult Create() => View();

        [HttpPost]
        public async Task<IActionResult> Create(CountryDto dto)
        {
            if (!ModelState.IsValid)
                return View(dto);

            await _countryService.AddAsync(dto);
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Edit(int id)
        {
            var country = await _countryService.GetByIdAsync(id);
            if (country == null) return NotFound();
            return View(country);
        }

        [HttpPost]
        public async Task<IActionResult> Edit(CountryDto dto)
        {
            if (!ModelState.IsValid)
                return View(dto);

            await _countryService.UpdateAsync(dto);
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Delete(int id)
        {
            var country = await _countryService.GetByIdAsync(id);
            if (country == null) return NotFound();
            return View(country);
        }

        [HttpPost, ActionName("Delete")]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            await _countryService.DeleteAsync(id);
            return RedirectToAction(nameof(Index));
        }
    }
}

