using Microsoft.AspNetCore.Mvc;

namespace APPR.Controllers
{
    public class VolunteersController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
