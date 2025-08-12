namespace MP_Andrew.Repositories
{
    public interface IMusicPortalRepository :
        IUserRepository,
        IRoleRepository,
        IGenreRepository,
        IPerformerRepository,
        IReleaseRepository,
        ISongRepository,
        ICommentRepository,
        IUnitOfWork
    {
    }
}