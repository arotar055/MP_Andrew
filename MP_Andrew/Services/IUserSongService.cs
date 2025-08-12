using MP_Andrew.Models;
using Microsoft.AspNetCore.Http;

namespace MP_Andrew.Services
{
    public interface IUserSongService
    {
        Task<int> CreateUserSongAsync(string songTitle, int releaseId, IFormFile audioFile, int uploadedByUserId);
    }
}