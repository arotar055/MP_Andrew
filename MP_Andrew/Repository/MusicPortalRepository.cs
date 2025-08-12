using MP_Andrew.Models;

namespace MP_Andrew.Repositories
{
    public class MusicPortalRepository : IMusicPortalRepository
    {
        private readonly UserRepository userRepository;
        private readonly RoleRepository roleRepository;
        private readonly GenreRepository genreRepository;
        private readonly PerformerRepository performerRepository;
        private readonly ReleaseRepository releaseRepository;
        private readonly SongRepository songRepository;
        private readonly CommentRepository commentRepository;
        private readonly UnitOfWork unitOfWork;

        public MusicPortalRepository(MusicPortalContext context)
        {
            userRepository = new UserRepository(context);
            roleRepository = new RoleRepository(context);
            genreRepository = new GenreRepository(context);
            performerRepository = new PerformerRepository(context);
            releaseRepository = new ReleaseRepository(context);
            songRepository = new SongRepository(context);
            commentRepository = new CommentRepository(context);
            unitOfWork = new UnitOfWork(context);
        }

        public Task<List<UserModel>> GetAllUsers()
        {
            return userRepository.GetAllUsers();
        }

        public Task<UserModel?> GetUserById(int id)
        {
            return userRepository.GetUserById(id);
        }

        public Task CreateUser(UserModel user)
        {
            return userRepository.CreateUser(user);
        }

        public Task DeleteUser(int id)
        {
            return userRepository.DeleteUser(id);
        }

        public Task<List<RoleModel>> GetAllRoles()
        {
            return roleRepository.GetAllRoles();
        }

        public Task<RoleModel?> GetRoleById(int id)
        {
            return roleRepository.GetRoleById(id);
        }

        public Task CreateRole(RoleModel role)
        {
            return roleRepository.CreateRole(role);
        }

        public void UpdateRole(RoleModel role)
        {
            roleRepository.UpdateRole(role);
        }

        public Task DeleteRole(int id)
        {
            return roleRepository.DeleteRole(id);
        }

        public Task<List<GenreModel>> GetAllGenres()
        {
            return genreRepository.GetAllGenres();
        }

        public Task<GenreModel?> GetGenreById(int id)
        {
            return genreRepository.GetGenreById(id);
        }

        public Task CreateGenre(GenreModel genre)
        {
            return genreRepository.CreateGenre(genre);
        }

        public void UpdateGenre(GenreModel genre)
        {
            genreRepository.UpdateGenre(genre);
        }

        public Task DeleteGenre(int id)
        {
            return genreRepository.DeleteGenre(id);
        }

        public Task<List<PerformerModel>> GetAllPerformers()
        {
            return performerRepository.GetAllPerformers();
        }

        public Task<PerformerModel?> GetPerformerById(int id)
        {
            return performerRepository.GetPerformerById(id);
        }

        public Task CreatePerformer(PerformerModel performer)
        {
            return performerRepository.CreatePerformer(performer);
        }

        public void UpdatePerformer(PerformerModel performer)
        {
            performerRepository.UpdatePerformer(performer);
        }

        public Task DeletePerformer(int id)
        {
            return performerRepository.DeletePerformer(id);
        }

        public Task<List<ReleaseModel>> GetAllReleases()
        {
            return releaseRepository.GetAllReleases();
        }

        public Task<ReleaseModel?> GetReleaseById(int id)
        {
            return releaseRepository.GetReleaseById(id);
        }

        public Task CreateRelease(ReleaseModel release)
        {
            return releaseRepository.CreateRelease(release);
        }

        public void UpdateRelease(ReleaseModel release)
        {
            releaseRepository.UpdateRelease(release);
        }

        public Task DeleteRelease(int id)
        {
            return releaseRepository.DeleteRelease(id);
        }

        public Task<List<SongModel>> GetAllSongs()
        {
            return songRepository.GetAllSongs();
        }

        public Task<SongModel?> GetSongById(int id)
        {
            return songRepository.GetSongById(id);
        }

        public Task CreateSong(SongModel song)
        {
            return songRepository.CreateSong(song);
        }

        public Task UpdateSong(SongModel song)
        {
            return songRepository.UpdateSong(song);
        }

        public Task DeleteSong(int id)
        {
            return songRepository.DeleteSong(id);
        }

        public Task<List<CommentModel>> GetAllComments()
        {
            return commentRepository.GetAllComments();
        }

        public Task<CommentModel?> GetCommentById(int id)
        {
            return commentRepository.GetCommentById(id);
        }

        public Task CreateComment(CommentModel comment)
        {
            return commentRepository.CreateComment(comment);
        }

        public void UpdateComment(CommentModel comment)
        {
            commentRepository.UpdateComment(comment);
        }

        public Task DeleteComment(int id)
        {
            return commentRepository.DeleteComment(id);
        }

        public Task Save()
        {
            return unitOfWork.Save();
        }
    }
}