using HorizonFutureVest.Application.DTOs;
using HorizonFutureVest.Infrastructure.Services;
using HorizonFutureVest.Persistence;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace HorizonFutureVest.Web.Controllers
{
    public class CountryIndicatorsController : Controller
    {
        private readonly CountryIndicatorService _service;
        private readonly ApplicationDbContext _context;

        public CountryIndicatorsController(CountryIndicatorService service, ApplicationDbContext context)
        {
            _service = service;
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var items = await _service.GetAllAsync();
            return View(items);
        }

        public async Task<IActionResult> Create()
        {
            ViewBag.Countries = await _context.Countries.ToListAsync();
            ViewBag.MacroIndicators = await _context.MacroIndicators.ToListAsync();
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Create(CountryIndicatorDto dto)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.Countries = await _context.Countries.ToListAsync();
                ViewBag.MacroIndicators = await _context.MacroIndicators.ToListAsync();
                return View(dto);
            }

            await _service.AddAsync(dto);
            return RedirectToAction(nameof(Index));
        }
    }
}

