using Microsoft.AspNetCore.Mvc;

namespace OpenLibraryMvc.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            return RedirectToAction("Index", "Books");
        }
    }
}
