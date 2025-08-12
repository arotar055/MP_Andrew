using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MP_Andrew.Models;

namespace MP_Andrew.Controllers
{
    public class HomeController : Controller
    {
        private readonly MusicPortalContext appDatabase;

        public HomeController(MusicPortalContext appDb)
        {
            appDatabase = appDb;
        }

        public IActionResult Index(
            string sortOrder,          
            int page = 1,               
            int pageSize = 8,           
            int? filterGenreId = null,  
            int? filterPerformerId = null
        )
        {
            var query = appDatabase.Releases
                .Include(r => r.Genre)
                .Include(r => r.Performer)
                .AsQueryable();

            if (filterGenreId.HasValue)
            {
                query = query.Where(r => r.GenreId == filterGenreId.Value);
            }

            if (filterPerformerId.HasValue)
            {
                query = query.Where(r => r.PerformerId == filterPerformerId.Value);
            }

            switch (sortOrder)
            {
                case "title_asc":
                    query = query.OrderBy(r => r.ReleaseTitle);
                    break;
                case "title_desc":
                    query = query.OrderByDescending(r => r.ReleaseTitle);
                    break;
                case "date_asc":
                    query = query.OrderBy(r => r.ReleaseDate);
                    break;
                case "date_desc":
                    query = query.OrderByDescending(r => r.ReleaseDate);
                    break;
                case "genre_asc":
                    query = query.OrderBy(r => r.Genre.GenreName);
                    break;
                case "genre_desc":
                    query = query.OrderByDescending(r => r.Genre.GenreName);
                    break;
                case "performer_asc":
                    query = query.OrderBy(r => r.Performer.LastName).ThenBy(r => r.Performer.FirstName);
                    break;
                case "performer_desc":
                    query = query
                        .OrderByDescending(r => r.Performer.LastName)
                        .ThenByDescending(r => r.Performer.FirstName);
                    break;
                default:
                    query = query.OrderBy(r => r.ReleaseId);
                    break;
            }

            var totalCount = query.Count();
            var totalPages = (int)Math.Ceiling(totalCount / (double)pageSize);
            if (page < 1) page = 1;
            if (page > totalPages && totalPages > 0) page = totalPages;
            var releasesPage = query
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToList();

            ViewBag.CurrentPage = page;
            ViewBag.TotalPages = totalPages;
            ViewBag.SortOrder = sortOrder;
            ViewBag.FilterGenreId = filterGenreId;
            ViewBag.FilterPerformerId = filterPerformerId;
            ViewBag.Genres = appDatabase.Genres.ToList();
            ViewBag.Performers = appDatabase.Performers.ToList();

            return View(releasesPage);
        }

        public IActionResult Privacy()
        {
            return View();
        }
    }
}