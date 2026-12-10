using Microsoft.AspNetCore.Mvc;

namespace GymManagement.Controllers
{

    public class HomeController : Controller
    {
        public IActionResult Index() => View();
    }
}
