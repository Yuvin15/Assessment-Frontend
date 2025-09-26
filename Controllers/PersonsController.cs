using Microsoft.AspNetCore.Mvc;

namespace WebApplication1.Controllers
{
    public class PersonsController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
