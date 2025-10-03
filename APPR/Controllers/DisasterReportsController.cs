using Microsoft.AspNetCore.Mvc;

namespace APPR.Controllers
{
    public class DisasterReportsController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
