using Microsoft.AspNetCore.Mvc;

namespace APPR.Controllers
{
    public class DonationsController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
