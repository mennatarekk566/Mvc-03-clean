using Microsoft.AspNetCore.Mvc;

namespace GymManagement.Controllers
{
    // NOT SEEN IN VIDEO (file exists in Solution Explorer; body assumed standard).
    public class HomeController : Controller
    {
        public IActionResult Index() => View();
    }
}
