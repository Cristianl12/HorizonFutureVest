using System.Diagnostics;
using HorizonFutureVest.Web.Models;
using Microsoft.AspNetCore.Mvc;



namespace HorizonFutureVest.Web.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }

        public IActionResult Error()
        {
            return View();
        }

    }
}
