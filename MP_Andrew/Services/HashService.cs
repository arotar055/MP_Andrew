using System.Security.Cryptography;
using System.Text;

namespace MP_Andrew.Services
{
    public class HashService : IHashService
    {
        public string ComputeHash(string pepper, string password)
        {
            var combined = pepper + password;
            byte[] passBytes = Encoding.Unicode.GetBytes(combined);
            byte[] hashBytes = SHA256.HashData(passBytes);
            return BitConverter.ToString(hashBytes).Replace("-", "");
        }

        public string GenerateSalt()
        {
            byte[] randomBuffer = new byte[16];
            using var rng = RandomNumberGenerator.Create();
            rng.GetBytes(randomBuffer);
            return BitConverter.ToString(randomBuffer).Replace("-", "");
        }
    }
}