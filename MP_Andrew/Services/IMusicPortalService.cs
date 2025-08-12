namespace MP_Andrew.Services
{
    public interface IMusicPortalService
    {
        Task<byte[]?> GetSongFile(string path);
    }
}