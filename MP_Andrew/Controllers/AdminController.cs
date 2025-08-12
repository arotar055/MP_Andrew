using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using MP_Andrew.Models;
using MP_Andrew.Services;

namespace MP_Andrew.Controllers
{
    public class AdminController : Controller
    {
        private readonly IAdminService adminServ;
        private readonly IAccountService accServ;
        private readonly IWebHostEnvironment envir;

        public AdminController(IAdminService adminService, IAccountService accService, IWebHostEnvironment env)
        {
            adminServ = adminService;
            accServ = accService;
            envir = env;
        }


        public async Task<IActionResult> Index()
        {
            var isAdmin = await adminServ.IsUserAdmin(HttpContext);
            if (!isAdmin)
            {
                return Content("You do not have permission to view this page.. <a href='/'>To the main page</a>");
            }

            var stats = await adminServ.GetPortalStats();
            ViewBag.ReleasesCount = stats.ReleasesCount;
            ViewBag.SongsCount = stats.SongsCount;
            ViewBag.PerformersCount = stats.PerformersCount;
            ViewBag.GenresCount = stats.GenresCount;
            ViewBag.UsersCount = stats.UsersCount;
            var allUsers = await adminServ.GetAllUsers();
            return View("Index", allUsers);
        }

        public async Task<IActionResult> Roles_Index()
        {
            var list = await adminServ.GetAllRoles();
            return View("Roles/Index", list);
        }

        public IActionResult Roles_Create()
        {
            return View("Roles/Create");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Roles_Create(RoleModel model)
        {
            if (!ModelState.IsValid) return View("Roles/Create", model);
            await adminServ.CreateRole(model);
            return RedirectToAction("Roles_Index");
        }

        public async Task<IActionResult> Roles_Edit(int id)
        {
            var item = await adminServ.GetRoleById(id);
            if (item == null) return NotFound();
            return View("Roles/Edit", item);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Roles_Edit(int id, RoleModel model)
        {
            if (id != model.RoleId) return NotFound();
            if (!ModelState.IsValid) return View("Roles/Edit", model);
            await adminServ.UpdateRole(model);
            return RedirectToAction("Roles_Index");
        }

        public async Task<IActionResult> Roles_Delete(int id)
        {
            var item = await adminServ.GetRoleById(id);
            if (item == null) return NotFound();
            return View("Roles/Delete", item);
        }

        [HttpPost, ActionName("Roles_Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Roles_Delete_Confirmed(int id)
        {
            await adminServ.DeleteRole(id);
            return RedirectToAction("Roles_Index");
        }

        public async Task<IActionResult> Users_Index()
        {
            var list = await adminServ.GetAllUsers();
            return View("Users/Index", list);
        }

        public async Task<IActionResult> Users_Create()
        {
            var rolesList = await adminServ.GetAllRoles();
            ViewBag.Roles = new SelectList(rolesList, "RoleId", "RoleTitle");
            return View("Users/Create");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Users_Create(UserModel model)
        {
            var rolesList = await adminServ.GetAllRoles();
            ViewBag.Roles = new SelectList(rolesList, "RoleId", "RoleTitle");
            if (!ModelState.IsValid) return View("Users/Create", model);
            try
            {
                var reg = new RegisterModel
                {
                    Login = model.UserNickname,
                    Password = model.Password,
                    ConfirmPassword = model.Password
                };
                await accServ.RegisterUserWithRole(reg, model.RoleId);
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", ex.Message);
                return View("Users/Create", model);
            }
            return RedirectToAction("Users_Index");
        }

        public async Task<IActionResult> Users_Delete(int id)
        {
            var user = await adminServ.GetUserById(id);
            if (user == null) return NotFound();
            return View("Users/Delete", user);
        }

        [HttpPost, ActionName("Users_Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Users_Delete_Confirmed(int id)
        {
            await adminServ.DeleteUser(id);
            return RedirectToAction("Users_Index");
        }

        public async Task<IActionResult> Genres_Index()
        {
            var genres = await adminServ.GetAllGenres();
            return View("Genres/Index", genres);
        }

        public IActionResult Genres_Create()
        {
            return View("Genres/Create");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Genres_Create(GenreModel model)
        {
            if (!ModelState.IsValid) return View("Genres/Create", model);
            await adminServ.CreateGenre(model);
            return RedirectToAction("Genres_Index");
        }

        public async Task<IActionResult> Genres_Edit(int id)
        {
            var genre = await adminServ.GetGenreById(id);
            if (genre == null) return NotFound();
            return View("Genres/Edit", genre);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Genres_Edit(int id, GenreModel model)
        {
            if (id != model.GenreId) return NotFound();
            if (!ModelState.IsValid) return View("Genres/Edit", model);
            try
            {
                await adminServ.UpdateGenre(model);
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", ex.Message);
                return View("Genres/Edit", model);
            }
            return RedirectToAction("Genres_Index");
        }

        public async Task<IActionResult> Genres_Delete(int id)
        {
            var genre = await adminServ.GetGenreById(id);
            if (genre == null) return NotFound();
            return View("Genres/Delete", genre);
        }

        [HttpPost, ActionName("Genres_Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Genres_Delete_Confirmed(int id)
        {
            await adminServ.DeleteGenre(id);
            return RedirectToAction("Genres_Index");
        }

        public async Task<IActionResult> Performers_Index()
        {
            var performers = await adminServ.GetAllPerformers();
            return View("Performers/Index", performers);
        }


        public IActionResult Performers_Create()
        {
            return View("Performers/Create");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Performers_Create(PerformerModel model)
        {
            if (!ModelState.IsValid) return View("Performers/Create", model);
            await adminServ.CreatePerformer(model);
            return RedirectToAction("Performers_Index");
        }

        public async Task<IActionResult> Performers_Edit(int id)
        {
            var performer = await adminServ.GetPerformerById(id);
            if (performer == null) return NotFound();
            return View("Performers/Edit", performer);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Performers_Edit(int id, PerformerModel model)
        {
            if (id != model.PerformerId) return NotFound();
            if (!ModelState.IsValid) return View("Performers/Edit", model);
            try
            {
                await adminServ.UpdatePerformer(model);
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", ex.Message);
                return View("Performers/Edit", model);
            }
            return RedirectToAction("Performers_Index");
        }

        public async Task<IActionResult> Performers_Delete(int id)
        {
            var performer = await adminServ.GetPerformerById(id);
            if (performer == null) return NotFound();
            return View("Performers/Delete", performer);
        }

        [HttpPost, ActionName("Performers_Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Performers_Delete_Confirmed(int id)
        {
            await adminServ.DeletePerformer(id);
            return RedirectToAction("Performers_Index");
        }

        public async Task<IActionResult> Releases_Index()
        {
            var list = await adminServ.GetAllReleases();
            return View("Releases/Index", list);
        }

        public async Task<IActionResult> Releases_Create()
        {
            var performers = await adminServ.GetAllPerformers();
            ViewBag.Performers = new SelectList(performers, "PerformerId", "FullName");
            var genres = await adminServ.GetAllGenres();
            ViewBag.Genres = new SelectList(genres, "GenreId", "GenreName");
            return View("Releases/Create");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Releases_Create(ReleaseModel model, IFormFile coverFile)
        {
            var performers = await adminServ.GetAllPerformers();
            ViewBag.Performers = new SelectList(performers, "PerformerId", "FullName", model.PerformerId);
            var genres = await adminServ.GetAllGenres();
            ViewBag.Genres = new SelectList(genres, "GenreId", "GenreName", model.GenreId);

            if (!ModelState.IsValid)
            {
                return View("Releases/Create", model);
            }

            if (coverFile != null && coverFile.Length > 0)
            {
                var allowedExtensions = new[] { ".jpg", ".jpeg", ".png", ".gif" };
                var ext = Path.GetExtension(coverFile.FileName).ToLowerInvariant();
                if (!allowedExtensions.Contains(ext))
                {
                    ModelState.AddModelError("coverFile", "Invalid file format. Only allowed JPG, JPEG, PNG or GIF.");
                    return View("Releases/Create", model);
                }
                var uniqueName = Guid.NewGuid() + ext;
                var savePath = Path.Combine(envir.WebRootPath, "images", uniqueName);
                using (var stream = new FileStream(savePath, FileMode.Create))
                {
                    await coverFile.CopyToAsync(stream);
                }
                model.CoverImagePath = Path.Combine("images", uniqueName);
            }
            else
            {
                model.CoverImagePath = "images/no_cover.png";
            }

            try
            {
                await adminServ.CreateRelease(model);
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", ex.Message);
                return View("Releases/Create", model);
            }

            return RedirectToAction("Releases_Index");
        }

        public async Task<IActionResult> Releases_Edit(int id)
        {
            var release = await adminServ.GetReleaseById(id);
            if (release == null) return NotFound();
            var performers = await adminServ.GetAllPerformers();
            ViewBag.Performers = new SelectList(performers, "PerformerId", "FullName", release.PerformerId);
            var genres = await adminServ.GetAllGenres();
            ViewBag.Genres = new SelectList(genres, "GenreId", "GenreName", release.GenreId);
            return View("Releases/Edit", release);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Releases_Edit(int id, ReleaseModel model)
        {
            if (id != model.ReleaseId)
                return NotFound();
            var existingRelease = await adminServ.GetReleaseById(id);
            if (existingRelease == null)
                return NotFound();
            ModelState.Remove(nameof(ReleaseModel.CoverFile));
            if (!ModelState.IsValid)
            {
                var performers = await adminServ.GetAllPerformers();
                ViewBag.Performers = new SelectList(performers, "PerformerId", "FullName", existingRelease.PerformerId);
                var genres = await adminServ.GetAllGenres();
                ViewBag.Genres = new SelectList(genres, "GenreId", "GenreName", existingRelease.GenreId);
                return View("Releases/Edit", model);
            }

            if (!string.IsNullOrWhiteSpace(model.ReleaseTitle))
                existingRelease.ReleaseTitle = model.ReleaseTitle;

            if (model.PerformerId != 0)
                existingRelease.PerformerId = model.PerformerId;

            if (model.GenreId != 0)
                existingRelease.GenreId = model.GenreId;

            if (!string.IsNullOrWhiteSpace(model.Description))
                existingRelease.Description = model.Description;

            if (model.ReleaseDate.HasValue)
                existingRelease.ReleaseDate = model.ReleaseDate.Value;

            if (model.CoverFile != null && model.CoverFile.Length > 0)
            {
                var allowedExtensions = new[] { ".jpg", ".jpeg", ".png", ".gif" };
                var ext = Path.GetExtension(model.CoverFile.FileName).ToLowerInvariant();
                if (!allowedExtensions.Contains(ext))
                {
                    ModelState.AddModelError("CoverFile", "Invalid file format. Allowed JPG, JPEG, PNG, GIF.");
                    var performers = await adminServ.GetAllPerformers();
                    ViewBag.Performers = new SelectList(performers, "PerformerId", "FullName", existingRelease.PerformerId);
                    var genres = await adminServ.GetAllGenres();
                    ViewBag.Genres = new SelectList(genres, "GenreId", "GenreName", existingRelease.GenreId);
                    return View("Releases/Edit", model);
                }

                if (!string.IsNullOrEmpty(existingRelease.CoverImagePath) &&
                    System.IO.File.Exists(Path.Combine(envir.WebRootPath, existingRelease.CoverImagePath)) &&
                    !existingRelease.CoverImagePath.EndsWith("no_cover.png"))
                {
                    System.IO.File.Delete(Path.Combine(envir.WebRootPath, existingRelease.CoverImagePath));
                }
                var uniqueName = Guid.NewGuid() + ext;
                var savePath = Path.Combine(envir.WebRootPath, "images", uniqueName);
                using (var stream = new FileStream(savePath, FileMode.Create))
                {
                    await model.CoverFile.CopyToAsync(stream);
                }
                existingRelease.CoverImagePath = Path.Combine("images", uniqueName);
            }

            try
            {
                await adminServ.UpdateRelease(existingRelease);
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", ex.Message);
                var performers = await adminServ.GetAllPerformers();
                ViewBag.Performers = new SelectList(performers, "PerformerId", "FullName", existingRelease.PerformerId);
                var genres = await adminServ.GetAllGenres();
                ViewBag.Genres = new SelectList(genres, "GenreId", "GenreName", existingRelease.GenreId);
                return View("Releases/Edit", model);
            }
            return RedirectToAction("Releases_Index");
        }

        public async Task<IActionResult> Releases_Delete(int id)
        {
            var release = await adminServ.GetReleaseById(id);
            if (release == null) return NotFound();
            return View("Releases/Delete", release);
        }

        [HttpPost, ActionName("Releases_Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Releases_Delete_Confirmed(int id)
        {
            var release = await adminServ.GetReleaseById(id);
            if (release == null) return NotFound();

            if (release.Songs != null)
            {
                foreach (var song in release.Songs)
                {
                    var fullSongPath = Path.Combine(envir.WebRootPath, song.FilePath);
                    if (System.IO.File.Exists(fullSongPath) && !song.FilePath.EndsWith("no_audio.mp3"))
                    {
                        System.IO.File.Delete(fullSongPath);
                    }
                }
            }

            if (!string.IsNullOrEmpty(release.CoverImagePath) &&
                !release.CoverImagePath.EndsWith("no_cover.png"))
            {
                var fullCoverPath = Path.Combine(envir.WebRootPath, release.CoverImagePath);
                if (System.IO.File.Exists(fullCoverPath))
                {
                    System.IO.File.Delete(fullCoverPath);
                }
            }
            await adminServ.DeleteRelease(id);
            return RedirectToAction("Releases_Index");
        }

        public async Task<IActionResult> Songs_Index()
        {
            var list = await adminServ.GetAllSongs();
            return View("Songs/Index", list);
        }

        public IActionResult Songs_Create()
        {
            var releases = adminServ.GetAllReleases().Result;
            ViewBag.Releases = new SelectList(releases, "ReleaseId", "ReleaseTitle");
            var users = adminServ.GetAllUsers().Result;
            ViewBag.Users = new SelectList(users, "UserId", "UserNickname");
            return View("Songs/Create");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Songs_Create(SongModel model)
        {
            var releases = await adminServ.GetAllReleases();
            ViewBag.Releases = new SelectList(releases, "ReleaseId", "ReleaseTitle", model.ReleaseId);
            var users = await adminServ.GetAllUsers();
            ViewBag.Users = new SelectList(users, "UserId", "UserNickname", model.UploadedByUserId);
            if (!ModelState.IsValid)
            {
                return View("Songs/Create", model);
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
                        return View("Songs/Create", model);
                    }
                    var uniqueName = Guid.NewGuid() + ext;
                    var savePath = Path.Combine(envir.WebRootPath, "audio", uniqueName);
                    using (var stream = new FileStream(savePath, FileMode.Create))
                    {
                        await model.AudioFile.CopyToAsync(stream);
                    }
                    model.FilePath = Path.Combine("audio", uniqueName);
                }
                else
                {
                    model.FilePath = "audio/no_audio.mp3";
                }
                await adminServ.CreateSong(model);
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", ex.Message);
                return View("Songs/Create", model);
            }
            return RedirectToAction("Songs_Index");
        }

        public async Task<IActionResult> Songs_Edit(int id)
        {
            var song = await adminServ.GetSongById(id);
            if (song == null) return NotFound();
            var releases = await adminServ.GetAllReleases();
            ViewBag.Releases = new SelectList(releases, "ReleaseId", "ReleaseTitle", song.ReleaseId);
            var users = await adminServ.GetAllUsers();
            ViewBag.Users = new SelectList(users, "UserId", "UserNickname", song.UploadedByUserId);
            return View("Songs/Edit", song);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Songs_Edit(int id, SongModel model)
        {
            if (id != model.SongId)
                return NotFound();
            var existingSong = await adminServ.GetSongById(id);
            if (existingSong == null)
                return NotFound();
            ModelState.Remove(nameof(SongModel.AudioFile));
            if (!ModelState.IsValid)
            {
                var releases = await adminServ.GetAllReleases();
                ViewBag.Releases = new SelectList(releases, "ReleaseId", "ReleaseTitle", model.ReleaseId);
                var users = await adminServ.GetAllUsers();
                ViewBag.Users = new SelectList(users, "UserId", "UserNickname", model.UploadedByUserId);
                return View("Songs/Edit", model);
            }

            try
            {
                if (!string.IsNullOrWhiteSpace(model.Title))
                    existingSong.Title = model.Title;

                if (model.ReleaseId != 0)
                    existingSong.ReleaseId = model.ReleaseId;

                if (model.UploadedByUserId != 0)
                    existingSong.UploadedByUserId = model.UploadedByUserId;

                if (model.AudioFile != null && model.AudioFile.Length > 0)
                {
                    var allowedExtensions = new[] { ".mp3", ".wav", ".ogg" };
                    var ext = Path.GetExtension(model.AudioFile.FileName).ToLowerInvariant();
                    if (!allowedExtensions.Contains(ext))
                    {
                        ModelState.AddModelError("AudioFile", "Invalid file format. Allowed MP3, WAV, OGG.");

                        var releases = await adminServ.GetAllReleases();
                        ViewBag.Releases = new SelectList(releases, "ReleaseId", "ReleaseTitle", model.ReleaseId);
                        var users = await adminServ.GetAllUsers();
                        ViewBag.Users = new SelectList(users, "UserId", "UserNickname", model.UploadedByUserId);

                        return View("Songs/Edit", model);
                    }

                    if (!string.IsNullOrEmpty(existingSong.FilePath) &&
                        !existingSong.FilePath.EndsWith("no_audio.mp3"))
                    {
                        var oldPath = Path.Combine(envir.WebRootPath, existingSong.FilePath);
                        if (System.IO.File.Exists(oldPath))
                        {
                            System.IO.File.Delete(oldPath);
                        }
                    }
                    var uniqueName = Guid.NewGuid() + ext;
                    var savePath = Path.Combine(envir.WebRootPath, "audio", uniqueName);
                    using (var stream = new FileStream(savePath, FileMode.Create))
                    {
                        await model.AudioFile.CopyToAsync(stream);
                    }
                    existingSong.FilePath = Path.Combine("audio", uniqueName);
                }
                await adminServ.UpdateSong(existingSong);
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", ex.Message);
                var releases = await adminServ.GetAllReleases();
                ViewBag.Releases = new SelectList(releases, "ReleaseId", "ReleaseTitle", model.ReleaseId);
                var users = await adminServ.GetAllUsers();
                ViewBag.Users = new SelectList(users, "UserId", "UserNickname", model.UploadedByUserId);
                return View("Songs/Edit", model);
            }
            return RedirectToAction("Songs_Index");
        }


        public async Task<IActionResult> Songs_Delete(int id)
        {
            var song = await adminServ.GetSongById(id);
            if (song == null) return NotFound();
            return View("Songs/Delete", song);
        }

        [HttpPost, ActionName("Songs_Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Songs_Delete_Confirmed(int id)
        {
            var song = await adminServ.GetSongById(id);
            if (song == null) return NotFound();

            if (!string.IsNullOrEmpty(song.FilePath) && !song.FilePath.EndsWith("no_audio.mp3"))
            {
                var fullPath = Path.Combine(envir.WebRootPath, song.FilePath);
                if (System.IO.File.Exists(fullPath))
                {
                    System.IO.File.Delete(fullPath);
                }
            }
            await adminServ.DeleteSong(id);
            return RedirectToAction("Songs_Index");
        }

        public async Task<IActionResult> Comments_Index()
        {
            var comments = await adminServ.GetAllComments();
            return View("Comments/Index", comments);
        }

        public async Task<IActionResult> Comments_Delete(int id)
        {
            var comment = await adminServ.GetCommentById(id);
            if (comment == null) return NotFound();
            return View("Comments/Delete", comment);
        }

        [HttpPost, ActionName("Comments_Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Comments_Delete_Confirmed(int id)
        {
            await adminServ.DeleteComment(id);
            return RedirectToAction("Comments_Index");
        }
    }
}