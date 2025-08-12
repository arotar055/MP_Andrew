using MP_Andrew.Models;

namespace MP_Andrew.Repositories
{
    public interface IPerformerRepository
    {
        Task<List<PerformerModel>> GetAllPerformers();
        Task<PerformerModel?> GetPerformerById(int id);
        Task CreatePerformer(PerformerModel performer);
        void UpdatePerformer(PerformerModel performer);
        Task DeletePerformer(int id);
    }
}