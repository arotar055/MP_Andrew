using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MP_Andrew.Models;
using MP_Andrew.Services;

namespace MP_Andrew.Controllers
{
    public class TrackController : Controller
    {
        private readonly MusicPortalContext appDatabase;
        private readonly ICommentService commentServ;

        public TrackController(MusicPortalContext appDb, ICommentService commentService)
        {
            appDatabase = appDb;
            commentServ = commentService;
        }

        public IActionResult Index()
        {
            ViewBag.UserName = HttpContext.Session.GetString("UserName");
            ViewBag.UserRole = HttpContext.Session.GetString("RoleTitle");
            return View();
        }

        public IActionResult Details(int id, int page = 1, int pageSize = 5)
        {
            var release = appDatabase.Releases
                .Include(r => r.Performer)
                .Include(r => r.Genre)
                .Include(r => r.Songs)
                    .ThenInclude(s => s.Comments)
                    .ThenInclude(c => c.User)
                .FirstOrDefault(r => r.ReleaseId == id);

            if (release == null)
                return NotFound("Release not found.");

            var allSongs = release.Songs?.ToList() ?? new List<SongModel>();
            int totalCount = allSongs.Count;
            int totalPages = (int)Math.Ceiling(totalCount / (double)pageSize);

            if (page < 1)
                page = 1;
            if (page > totalPages && totalPages > 0)
                page = totalPages;

            var pagedSongs = allSongs
                .OrderBy(s => s.SongId)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToList();
            release.Songs = pagedSongs;
            ViewBag.SongCurrentPage = page;
            ViewBag.SongTotalPages = totalPages;
            ViewBag.PageSize = pageSize;

            var comments = appDatabase.Comments
                .Include(c => c.User)
                .Include(c => c.Song)
                .Where(c => c.Song.ReleaseId == id)
                .ToList();
            ViewBag.Comments = comments;

            ViewBag.UserId = HttpContext.Session.GetInt32("UserId");
            return View(release);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AddComment(int song_id, string comment_text, int id)
        {
            var userId = HttpContext.Session.GetInt32("UserId");
            if (userId == null)
            {
                return Content("You are not logged in. <a href='/account/login'>Войти</a>");
            }

            if (song_id <= 0)
            {
                ModelState.AddModelError("song_id", "Select a song");
            }

            if (string.IsNullOrWhiteSpace(comment_text))
            {
                ModelState.AddModelError("comment_text", "Enter your comment text");
            }

            if (!ModelState.IsValid)
            {
                var release = appDatabase.Releases
                    .Include(r => r.Performer)
                    .Include(r => r.Genre)
                    .Include(r => r.Songs)
                        .ThenInclude(s => s.Comments)
                        .ThenInclude(c => c.User)
                    .FirstOrDefault(r => r.ReleaseId == id);

                if (release == null)
                    return NotFound("Release not found.");

                var allSongs = release.Songs?.ToList() ?? new List<SongModel>();
                int pageSize = 5;
                int page = 1;
                int totalCount = allSongs.Count;
                int totalPages = (int)Math.Ceiling(totalCount / (double)pageSize);

                var pagedSongs = allSongs
                    .OrderBy(s => s.SongId)
                    .Skip((page - 1) * pageSize)
                    .Take(pageSize)
                    .ToList();
                release.Songs = pagedSongs;

                ViewBag.SongCurrentPage = page;
                ViewBag.SongTotalPages = totalPages;
                ViewBag.PageSize = pageSize;

                var comments = appDatabase.Comments
                    .Include(c => c.User)
                    .Include(c => c.Song)
                    .Where(c => c.Song.ReleaseId == id)
                    .ToList();

                ViewBag.Comments = comments;
                ViewBag.UserId = userId;

                return View("Details", release);
            }

            var newComment = new CommentModel
            {
                SongId = song_id,
                UserId = userId.Value,
                CommentText = comment_text,
                CommentDate = DateTime.Now
            };
            await commentServ.CreateComment(newComment);

            var song = await appDatabase.Songs.FindAsync(song_id);
            if (song == null)
                return RedirectToAction("Index", "Home");

            return RedirectToAction("Details", new { id = song.ReleaseId });
        }

        public IActionResult Download(string file)
        {
            if (string.IsNullOrWhiteSpace(file)) return NotFound();
            var path = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", file);
            if (!System.IO.File.Exists(path)) return NotFound();

            var contentType = "application/octet-stream";
            var fileName = Path.GetFileName(path);
            return File(System.IO.File.ReadAllBytes(path), contentType, fileName);
        }
    }
}