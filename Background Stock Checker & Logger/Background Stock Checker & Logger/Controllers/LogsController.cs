using Microsoft.AspNetCore.Mvc;
namespace Background_Stock_Checker___Logger.Controllers
{
    public class LogsController : Controller
    {
        public IActionResult Index()
        {
            var logs = System.IO.File.ReadAllLines("Logs/app-log.txt");
            return View(logs);
        }
    }
}
