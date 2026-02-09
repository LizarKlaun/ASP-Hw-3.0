using ASP_Hw_3._0.Services;
using Microsoft.AspNetCore.Mvc;

namespace ASP_Hw_3._0.Controllers
{
    public class HomeController : Controller
    {
        private readonly OmdbService _omdbService;

        public HomeController(OmdbService omdbService)
        {
            _omdbService = omdbService;
        }

        [HttpGet]
        public IActionResult Index()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Index(string title)
        {
            if (string.IsNullOrWhiteSpace(title))
                return View();

            var movie = await _omdbService.GetMovieByTitleAsync(title);

            if (movie == null || movie.Response == "False")
            {
                ViewBag.Error = movie?.Error ?? "Фильм не найден";
                return View();
            }

            return View(movie);
        }
    }
}
