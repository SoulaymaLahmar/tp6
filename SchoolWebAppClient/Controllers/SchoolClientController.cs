using Microsoft.AspNetCore.Mvc;

namespace SchoolWebAppClient.Controllers
{
    public class SchoolClientController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
