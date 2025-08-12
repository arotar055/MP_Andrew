using MP_Andrew.Models;

namespace MP_Andrew.Services
{
    public interface IAdminService
    {
        Task<bool> IsUserAdmin(HttpContext httpContext);
        Task<PortalStats> GetPortalStats();

        Task<List<RoleModel>> GetAllRoles();
        Task<RoleModel?> GetRoleById(int id);
        Task CreateRole(RoleModel model);
        Task UpdateRole(RoleModel model);
        Task DeleteRole(int id);

        Task<List<UserModel>> GetAllUsers();
        Task<UserModel?> GetUserById(int id);
        Task DeleteUser(int id);

        Task<List<GenreModel>> GetAllGenres();
        Task<GenreModel?> GetGenreById(int id);
        Task CreateGenre(GenreModel model);
        Task UpdateGenre(GenreModel model);
        Task DeleteGenre(int id);

        Task<List<PerformerModel>> GetAllPerformers();
        Task<PerformerModel?> GetPerformerById(int id);
        Task CreatePerformer(PerformerModel model);
        Task UpdatePerformer(PerformerModel model);
        Task DeletePerformer(int id);

        Task<List<ReleaseModel>> GetAllReleases();
        Task<ReleaseModel?> GetReleaseById(int id);
        Task CreateRelease(ReleaseModel model);
        Task UpdateRelease(ReleaseModel model);
        Task DeleteRelease(int id);

        Task<List<SongModel>> GetAllSongs();
        Task<SongModel?> GetSongById(int id);
        Task CreateSong(SongModel model);
        Task UpdateSong(SongModel song);
        Task DeleteSong(int id);

        Task<List<CommentModel>> GetAllComments();
        Task<CommentModel?> GetCommentById(int id);
        Task DeleteComment(int id);
    }
}