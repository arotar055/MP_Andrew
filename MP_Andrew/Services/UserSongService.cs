using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using System.IO;
using MP_Andrew.Models;
using MP_Andrew.Repositories;

namespace MP_Andrew.Services
{
    public class UserSongService : IUserSongService
    {
        private readonly IMusicPortalRepository repos;
        private readonly IWebHostEnvironment env;
        public UserSongService(IMusicPortalRepository repository, IWebHostEnvironment environment)
        {
            repos = repository;
            env = environment;
        }

        public async Task<int> CreateUserSongAsync(string songTitle, int releaseId, IFormFile audioFile, int uploadedByUserId)
        {
            if (audioFile == null || audioFile.Length == 0)
                throw new ArgumentException("File not uploaded.");
            string uploadsFolder = Path.Combine(env.WebRootPath, "audio");
            if (!Directory.Exists(uploadsFolder))
            {
                Directory.CreateDirectory(uploadsFolder);
            }
            string uniqueFileName = Guid.NewGuid().ToString() + Path.GetExtension(audioFile.FileName);
            string filePath = Path.Combine(uploadsFolder, uniqueFileName);
            using (var stream = new FileStream(filePath, FileMode.Create))
            {
                await audioFile.CopyToAsync(stream);
            }
            string dbFilePath = $"audio/{uniqueFileName}";
            var newSong = new SongModel
            {
                Title = songTitle,
                ReleaseId = releaseId,
                FilePath = dbFilePath,
                UploadedByUserId = uploadedByUserId
            };
            await repos.CreateSong(newSong);
            await repos.Save();
            return newSong.SongId;
        }
    }
}