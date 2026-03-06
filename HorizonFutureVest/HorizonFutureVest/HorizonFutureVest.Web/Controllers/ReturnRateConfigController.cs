using HorizonFutureVest.Application.DTOs;
//using HorizonFutureVest.Application.Services;
using HorizonFutureVest.Infrastructure.Services;
using Microsoft.AspNetCore.Mvc;

namespace HorizonFutureVest.Web.Controllers
{
    public class ReturnRateConfigController : Controller
    {
        private readonly ReturnRateConfigService _service;

        public ReturnRateConfigController(ReturnRateConfigService service)
        {
            _service = service;
        }

        public async Task<IActionResult> Index()
        {
            var config = await _service.GetConfigAsync() ?? new ReturnRateConfigDto();
            return View(config);
        }

        [HttpPost]
        public async Task<IActionResult> Index(ReturnRateConfigDto dto)
        {
            if (!ModelState.IsValid) return View(dto);
            await _service.SaveAsync(dto);
            ViewBag.Message = "Configuración guardada correctamente.";
            return View(dto);
        }
    }
}

