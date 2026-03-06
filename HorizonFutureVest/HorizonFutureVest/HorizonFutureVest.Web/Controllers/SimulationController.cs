//using HorizonFutureVest.Application.Services;
using HorizonFutureVest.Infrastructure.Services;
using HorizonFutureVest.Persistence;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace HorizonFutureVest.Web.Controllers
{
    public class SimulationController : Controller
    {
        private readonly SimulationService _simulationService;
        private readonly ApplicationDbContext _context;

        public SimulationController(SimulationService simulationService, ApplicationDbContext context)
        {
            _simulationService = simulationService;
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            ViewBag.Countries = await _context.Countries.ToListAsync();
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Index(int countryId, int year)
        {
            var result = await _simulationService.CalculateReturnRateAsync(countryId, year);
            ViewBag.Result = result == null ? "No hay datos suficientes" : $"{result:F2}%";

            ViewBag.Countries = await _context.Countries.ToListAsync();
            return View();
        }
    }
}
