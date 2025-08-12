using MP_Andrew.Models;
using MP_Andrew.Repositories;

namespace MP_Andrew.Services
{
    public class PortalStats
    {
        public int ReleasesCount { get; set; }
        public int SongsCount { get; set; }
        public int PerformersCount { get; set; }
        public int GenresCount { get; set; }
        public int UsersCount { get; set; }
    }

    public class AdminService : IAdminService
    {
        private readonly IMusicPortalRepository repos;
        private readonly IHashService hashServ;

        public AdminService(IMusicPortalRepository repo, IHashService hashService)
        {
            repos = repo;
            hashServ = hashService;
        }

        public async Task<bool> IsUserAdmin(HttpContext httpContext)
        {
            var role = httpContext.Session.GetString("RoleTitle");
            return role == "Admin";
        }

        public async Task<PortalStats> GetPortalStats()
        {
            var releases = await repos.GetAllReleases();
            var songs = await repos.GetAllSongs();
            var performers = await repos.GetAllPerformers();
            var genres = await repos.GetAllGenres();
            var users = await repos.GetAllUsers();

            return new PortalStats
            {
                ReleasesCount = releases.Count,
                SongsCount = songs.Count,
                PerformersCount = performers.Count,
                GenresCount = genres.Count,
                UsersCount = users.Count
            };
        }

        public async Task<List<RoleModel>> GetAllRoles()
        {
            return await repos.GetAllRoles();
        }

        public async Task<RoleModel?> GetRoleById(int id)
        {
            return await repos.GetRoleById(id);
        }

        public async Task CreateRole(RoleModel model)
        {
            await repos.CreateRole(model);
            await repos.Save();
        }

        public async Task UpdateRole(RoleModel model)
        {
            repos.UpdateRole(model);
            await repos.Save();
        }

        public async Task DeleteRole(int id)
        {
            await repos.DeleteRole(id);
            await repos.Save();
        }

        public async Task<List<UserModel>> GetAllUsers()
        {
            return await repos.GetAllUsers();
        }

        public async Task<UserModel?> GetUserById(int id)
        {
            return await repos.GetUserById(id);
        }

        public async Task DeleteUser(int id)
        {
            await repos.DeleteUser(id);
            await repos.Save();
        }

        public async Task<List<GenreModel>> GetAllGenres()
        {
            return await repos.GetAllGenres();
        }

        public async Task<GenreModel?> GetGenreById(int id)
        {
            return await repos.GetGenreById(id);
        }

        public async Task CreateGenre(GenreModel model)
        {
            await repos.CreateGenre(model);
            await repos.Save();
        }

        public async Task UpdateGenre(GenreModel model)
        {
            repos.UpdateGenre(model);
            await repos.Save();
        }

        public async Task DeleteGenre(int id)
        {
            await repos.DeleteGenre(id);
            await repos.Save();
        }

        public async Task<List<PerformerModel>> GetAllPerformers()
        {
            return await repos.GetAllPerformers();
        }

        public async Task<PerformerModel?> GetPerformerById(int id)
        {
            return await repos.GetPerformerById(id);
        }

        public async Task CreatePerformer(PerformerModel model)
        {
            await repos.CreatePerformer(model);
            await repos.Save();
        }

        public async Task UpdatePerformer(PerformerModel model)
        {
            repos.UpdatePerformer(model);
            await repos.Save();
        }

        public async Task DeletePerformer(int id)
        {
            await repos.DeletePerformer(id);
            await repos.Save();
        }

        public async Task<List<ReleaseModel>> GetAllReleases()
        {
            return await repos.GetAllReleases();
        }

        public async Task<ReleaseModel?> GetReleaseById(int id)
        {
            return await repos.GetReleaseById(id);
        }

        public async Task CreateRelease(ReleaseModel model)
        {
            await repos.CreateRelease(model);
            await repos.Save();
        }

        public async Task UpdateRelease(ReleaseModel model)
        {
            repos.UpdateRelease(model);
            await repos.Save();
        }

        public async Task DeleteRelease(int id)
        {
            await repos.DeleteRelease(id);
            await repos.Save();
        }

        public async Task<List<SongModel>> GetAllSongs()
        {
            return await repos.GetAllSongs();
        }

        public async Task<SongModel?> GetSongById(int id)
        {
            return await repos.GetSongById(id);
        }

        public async Task CreateSong(SongModel model)
        {
            await repos.CreateSong(model);
            await repos.Save();
        }

        public async Task UpdateSong(SongModel song)
        {
            await repos.UpdateSong(song);
            await repos.Save();
        }

        public async Task DeleteSong(int id)
        {
            await repos.DeleteSong(id);
            await repos.Save();
        }

        public async Task<List<CommentModel>> GetAllComments()
        {
            return await repos.GetAllComments();
        }

        public async Task<CommentModel?> GetCommentById(int id)
        {
            return await repos.GetCommentById(id);
        }

        public async Task DeleteComment(int id)
        {
            await repos.DeleteComment(id);
            await repos.Save();
        }
    }
}