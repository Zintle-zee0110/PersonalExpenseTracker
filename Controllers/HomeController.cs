
using Microsoft.AspNetCore.Mvc;

namespace PersonalExpenseTracker.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            ViewData["Title"] = "Personal Expense Tracker";

            return View();
        }
    }
}
