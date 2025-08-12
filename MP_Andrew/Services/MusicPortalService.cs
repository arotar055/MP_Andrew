namespace MP_Andrew.Services
{
    public class MusicPortalService : IMusicPortalService
    {
        public async Task<byte[]?> GetSongFile(string path)
        {
            if (!File.Exists(path)) return null;
            return await File.ReadAllBytesAsync(path);
        }
    }
}