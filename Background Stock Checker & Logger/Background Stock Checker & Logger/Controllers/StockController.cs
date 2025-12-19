using Background_Stock_Checker___Logger.Services;
using Microsoft.AspNetCore.Mvc;
namespace Background_Stock_Checker___Logger.Controllers
{
    public class StockController : Controller
    {
        private readonly StockService _stock;

        public StockController(StockService stock)
        {
            _stock = stock;
        }

        public IActionResult Index()
        {
            var products = _stock.GetProducts();
            return View(products);
        }

        public IActionResult ManualCheck()
        {
            _stock.CheckStock();
            TempData["Msg"] = "Manual stock check completed!";
            return RedirectToAction("Index");
        }
    }
}
