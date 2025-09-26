using Microsoft.AspNetCore.Mvc;

namespace WebApplication1.Controllers
{
    public class TransactionsController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
