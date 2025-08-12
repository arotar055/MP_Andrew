namespace MP_Andrew.Services
{
    public interface IHashService
    {
        string ComputeHash(string pepper, string password);
        string GenerateSalt();
    }
}