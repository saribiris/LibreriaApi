using Microsoft.AspNetCore.Mvc;
using OpenLibraryMvc.Services;
using OpenLibraryMvc.Models;

namespace OpenLibraryMvc.Controllers
{
    public class BooksController : Controller
    {
        private readonly IOpenLibraryClient _client;

        public BooksController(IOpenLibraryClient client)
        {
            _client = client;
        }

        public async Task<IActionResult> Index(string q)
        {
            ViewBag.Query = q; // ✅ Pasamos el valor del input a la vista

            if (string.IsNullOrWhiteSpace(q))
            {
                return View(new List<BookViewModel>());
            }

            var results = await _client.SearchAsync(q);
            return View(results);
        }
    }
}
