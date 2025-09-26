using Microsoft.AspNetCore.Mvc;

namespace WebApplication1.Controllers
{
    public class AccountsController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
