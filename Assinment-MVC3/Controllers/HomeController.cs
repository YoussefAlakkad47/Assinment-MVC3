using Assinment_MVC3.Models;
using Assinment_MVC3.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;

namespace Assinment_MVC3.Controllers
{
    [Authorize]
    public class HomeController : Controller
    {
        private readonly IAnalyticsService _analytics;

        public HomeController(IAnalyticsService analytics)
        {
            _analytics = analytics;
        }

        public async Task<IActionResult> Index()
        {
            ViewData["Title"] = "Dashboard";
            return View(await _analytics.GetAsync());
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [AllowAnonymous]
        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
