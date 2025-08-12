using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using MP_Andrew.Models;
using MP_Andrew.Repositories;
using MP_Andrew.Services;

namespace MP_Andrew.Controllers
{
    public class UserSongsController : Controller
    {
        private readonly IUserSongService userSongServ;
        private readonly IMusicPortalRepository repos;

        public UserSongsController(IUserSongService userSongService, IMusicPortalRepository repository)
        {
            userSongServ = userSongService;
            repos = repository;
        }

        [HttpGet]
        [ActionName("User_Songs_Create")]
        public async Task<IActionResult> User_Songs_Create_Get()
        {
            var allReleases = await repos.GetAllReleases();
            ViewBag.Releases = allReleases.Select(r => new SelectListItem
            {
                Value = r.ReleaseId.ToString(),
                Text = $"{r.ReleaseTitle} ({r.Genre?.GenreName})"
            }).ToList();
            return View("Create");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [ActionName("User_Songs_Create")]
        public async Task<IActionResult> User_Songs_Create_Post(SongModel model)
        {
            int? currentUserId = HttpContext.Session.GetInt32("UserId");
            if (currentUserId == null)
            {
                return RedirectToAction("Login", "Account");
            }
            model.UploadedByUserId = currentUserId.Value;

            if (!ModelState.IsValid)
            {
                var allReleases = await repos.GetAllReleases();
                ViewBag.Releases = allReleases.Select(r => new SelectListItem
                {
                    Value = r.ReleaseId.ToString(),
                    Text = $"{r.ReleaseTitle} ({r.Genre?.GenreName})"
                }).ToList();
                return View("Create", model);
            }

            try
            {
                if (model.AudioFile != null && model.AudioFile.Length > 0)
                {
                    var allowedExtensions = new[] { ".mp3", ".wav", ".ogg" };
                    var ext = Path.GetExtension(model.AudioFile.FileName).ToLowerInvariant();
                    if (!allowedExtensions.Contains(ext))
                    {
                        ModelState.AddModelError("AudioFile", "Invalid file format. Allowed MP3, WAV, OGG.");
                        var allReleases = await repos.GetAllReleases();
                        ViewBag.Releases = allReleases.Select(r => new SelectListItem
                        {
                            Value = r.ReleaseId.ToString(),
                            Text = $"{r.ReleaseTitle} ({r.Genre?.GenreName})"
                        }).ToList();
                        return View("Create", model);
                    }
                }
                else
                {
                    ModelState.AddModelError("AudioFile", "File not uploaded.");
                    var allReleases = await repos.GetAllReleases();
                    ViewBag.Releases = allReleases.Select(r => new SelectListItem
                    {
                        Value = r.ReleaseId.ToString(),
                        Text = $"{r.ReleaseTitle} ({r.Genre?.GenreName})"
                    }).ToList();
                    return View("Create", model);
                }

                int newSongId = await userSongServ.CreateUserSongAsync(
                    model.Title,
                    model.ReleaseId,
                    model.AudioFile,
                    model.UploadedByUserId
                );
                TempData["SuccessMessage"] = "The song has been successfully uploaded.!";
                return RedirectToAction("Details", "Track", new { id = model.ReleaseId });
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", $"Error loading: {ex.Message}");
                var allReleases = await repos.GetAllReleases();
                ViewBag.Releases = allReleases.Select(r => new SelectListItem
                {
                    Value = r.ReleaseId.ToString(),
                    Text = $"{r.ReleaseTitle} ({r.Genre?.GenreName})"
                }).ToList();
                return View("Create", model);
            }
        }
    }
}