using MP_Andrew.Models;

namespace MP_Andrew.Repositories
{
    public interface IReleaseRepository
    {
        Task<List<ReleaseModel>> GetAllReleases();
        Task<ReleaseModel?> GetReleaseById(int id);
        Task CreateRelease(ReleaseModel release);
        void UpdateRelease(ReleaseModel release);
        Task DeleteRelease(int id);
    }
}