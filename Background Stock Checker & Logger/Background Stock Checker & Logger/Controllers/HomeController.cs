using System.Diagnostics;
using Background_Stock_Checker___Logger.Services;
using Microsoft.AspNetCore.Mvc;

namespace Background_Stock_Checker___Logger.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly StockService _stock;

        public HomeController(ILogger<HomeController> logger, StockService stock)
        {
            _logger = logger;
            _stock = stock;
        }

        public IActionResult Index()
        {
            HttpContext.Session.SetString("LastCheck",
                _stock.LastCheckTime.ToString());

            ViewBag.LastCheck = _stock.LastCheckTime;

            return View();
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View();
        }
    }
}
