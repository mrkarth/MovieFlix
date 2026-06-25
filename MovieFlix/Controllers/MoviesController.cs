using Microsoft.AspNetCore.Mvc;
using MovieFlix.Services;

namespace MovieFlix.Controllers
{
    public class MoviesController : Controller
    {
        private readonly MovieService _movieService;

        public MoviesController(MovieService movieService)
        {
            _movieService = movieService;
        }

        public async Task<IActionResult> Index(string searchTerm = "")
        {
            var movies =
                await _movieService.SearchMovies(searchTerm);

            ViewBag.SearchTerm = searchTerm;

            return View(movies);
        }
    }
}