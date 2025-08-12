using Microsoft.EntityFrameworkCore;

namespace MP_Andrew.Models
{
    public class MusicPortalContext : DbContext
    {
        public DbSet<RoleModel> Roles => Set<RoleModel>();
        public DbSet<UserModel> Users => Set<UserModel>();
        public DbSet<GenreModel> Genres => Set<GenreModel>();
        public DbSet<PerformerModel> Performers => Set<PerformerModel>();
        public DbSet<ReleaseModel> Releases => Set<ReleaseModel>();
        public DbSet<SongModel> Songs => Set<SongModel>();
        public DbSet<CommentModel> Comments => Set<CommentModel>();
        public MusicPortalContext(DbContextOptions<MusicPortalContext> options)
            : base(options)
        {
            if (Database.EnsureCreated())
            {
                fillSeedData();
            }
        }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            builder.Entity<RoleModel>(entity =>
            {
                entity.ToTable("Roles");
                entity.HasKey(e => e.RoleId);
                entity.Property(e => e.RoleId).HasColumnName("RoleID");
                entity.Property(e => e.RoleTitle).HasColumnName("RoleTitle");
            });

            builder.Entity<UserModel>(entity =>
            {
                entity.ToTable("Users");
                entity.HasKey(e => e.UserId);
                entity.Property(e => e.UserId).HasColumnName("UserID");
                entity.Property(e => e.UserNickname).HasColumnName("UserNickname");
                entity.Property(e => e.Password).HasColumnName("PasswordHash");
                entity.Property(e => e.Pepper).HasColumnName("Pepper");
                entity.Property(e => e.RoleId).HasColumnName("RoleID");

                entity.HasOne(u => u.Role)
                      .WithMany()
                      .HasForeignKey(u => u.RoleId)
                      .OnDelete(DeleteBehavior.Cascade);
            });

            builder.Entity<GenreModel>(entity =>
            {
                entity.ToTable("Genres");
                entity.HasKey(e => e.GenreId);
                entity.Property(e => e.GenreId).HasColumnName("GenreID");
                entity.Property(e => e.GenreName).HasColumnName("GenreName");
            });

            builder.Entity<PerformerModel>(entity =>
            {
                entity.ToTable("Performers");
                entity.HasKey(e => e.PerformerId);
                entity.Property(e => e.PerformerId).HasColumnName("PerformerID");
                entity.Property(e => e.LastName).HasColumnName("LastName");
                entity.Property(e => e.FirstName).HasColumnName("FirstName");
            });

            builder.Entity<ReleaseModel>(entity =>
            {
                entity.ToTable("Releases");
                entity.HasKey(e => e.ReleaseId);
                entity.Property(e => e.ReleaseId).HasColumnName("ReleaseID");
                entity.Property(e => e.PerformerId).HasColumnName("PerformerID");
                entity.Property(e => e.GenreId).HasColumnName("GenreID");
                entity.Property(e => e.ReleaseTitle).HasColumnName("ReleaseTitle");
                entity.Property(e => e.Description).HasColumnName("Description");
                entity.Property(e => e.ReleaseDate).HasColumnName("ReleaseDate");
                entity.Property(e => e.CoverImagePath).HasColumnName("CoverImagePath");

                entity.HasOne(r => r.Performer)
                      .WithMany()
                      .HasForeignKey(r => r.PerformerId)
                      .OnDelete(DeleteBehavior.Cascade);

                entity.HasOne(r => r.Genre)
                      .WithMany()
                      .HasForeignKey(r => r.GenreId)
                      .OnDelete(DeleteBehavior.Cascade);
            });

            builder.Entity<SongModel>(entity =>
            {
                entity.ToTable("Songs");
                entity.HasKey(s => s.SongId);
                entity.Property(s => s.SongId).HasColumnName("SongID");
                entity.Property(s => s.ReleaseId).HasColumnName("ReleaseID");
                entity.Property(s => s.Title).HasColumnName("Title");
                entity.Property(s => s.FilePath).HasColumnName("FilePath");
                entity.Property(s => s.UploadedByUserId).HasColumnName("UploadedByUserID");

                entity.HasOne(s => s.Release)
                    .WithMany(r => r.Songs)
                    .HasForeignKey(s => s.ReleaseId)
                    .HasConstraintName("FK_Songs_Releases")
                    .OnDelete(DeleteBehavior.Cascade);

                entity.HasOne(s => s.UploadedByUser)
                    .WithMany()
                    .HasForeignKey(s => s.UploadedByUserId)
                    .OnDelete(DeleteBehavior.Cascade);
            });

            builder.Entity<CommentModel>(entity =>
            {
                entity.ToTable("Comments");
                entity.HasKey(c => c.CommentId);
                entity.Property(c => c.CommentId).HasColumnName("CommentID");
                entity.Property(c => c.SongId).HasColumnName("SongID");
                entity.Property(c => c.UserId).HasColumnName("UserID");
                entity.Property(c => c.CommentText).HasColumnName("CommentText");
                entity.Property(c => c.CommentDate).HasColumnName("CommentDate")
                      .HasDefaultValueSql("GETDATE()");

                entity.HasOne(c => c.Song)
                    .WithMany()
                    .HasForeignKey(c => c.SongId)
                    .OnDelete(DeleteBehavior.Cascade);

                entity.HasOne(c => c.User)
                    .WithMany()
                    .HasForeignKey(c => c.UserId)
                    .OnDelete(DeleteBehavior.Restrict);
            });
        }

        private void fillSeedData()
        {
            if (Roles.Any()) return;

            var adminRole = new RoleModel { RoleTitle = "Admin" };
            var userRole = new RoleModel { RoleTitle = "User" };
            Roles.AddRange(adminRole, userRole);
            SaveChanges();

            var adminUser = new UserModel
            {
                UserNickname = "superadmin",
                Password = "A69507D08748F943FACCBB680F0B9DC8AE8328C39093F802DADE93E66CEB7AC1",
                Pepper = "pepperAlpha",
                RoleId = adminRole.RoleId
            };
            var regularUser = new UserModel
            {
                UserNickname = "johndoe",
                Password = "EA046A14DBA513926BF694BC8D80F645AE021EB8C48BF5BD384717267C1F2EC9",
                Pepper = "pepperBeta",
                RoleId = userRole.RoleId
            };
            Users.AddRange(adminUser, regularUser);
            SaveChanges();

            var genreList = new[]
            {
                new GenreModel { GenreName = "Hip-Hop" },
                new GenreModel { GenreName = "Electronic" },
                new GenreModel { GenreName = "Classical" },
                new GenreModel { GenreName = "Reggae" },
                new GenreModel { GenreName = "Blues" },
                new GenreModel { GenreName = "Country" }
            };
            Genres.AddRange(genreList);
            SaveChanges();

            var performersList = new[]
            {
                new PerformerModel { FirstName = "Ludwig", LastName = "Beethoven" },
                new PerformerModel { FirstName = "Bob", LastName = "Marley" },
                new PerformerModel { FirstName = "Miles", LastName = "Davis" },
                new PerformerModel { FirstName = "Taylor", LastName = "Swift" }
            };
            Performers.AddRange(performersList);
            SaveChanges();

            var performer1 = performersList[0];
            var performer2 = performersList[1];
            var performer3 = performersList[2];
            var performer4 = performersList[3];

            var releaseList = new[]
            {
                new ReleaseModel {
                    PerformerId = performer1.PerformerId, GenreId = genreList[2].GenreId,
                    ReleaseTitle = "Symphony No. 5",
                    Description = "A masterpiece of classical music.",
                    ReleaseDate = new DateTime(1808, 12, 22),
                    CoverImagePath = "images/beethoven5.jpg"
                },
                new ReleaseModel {
                    PerformerId = performer2.PerformerId, GenreId = genreList[3].GenreId,
                    ReleaseTitle = "Exodus",
                    Description = "A landmark album in reggae music.",
                    ReleaseDate = new DateTime(1977, 5, 1),
                    CoverImagePath = "images/exodus.jpg"
                },
                new ReleaseModel {
                    PerformerId = performer3.PerformerId, GenreId = genreList[4].GenreId,
                    ReleaseTitle = "Kind of Blue",
                    Description = "A legendary jazz album with soulful improvisations.",
                    ReleaseDate = new DateTime(1959, 8, 17),
                    CoverImagePath = "images/kind_of_blue.jpg"
                },
                new ReleaseModel {
                    PerformerId = performer4.PerformerId, GenreId = genreList[5].GenreId,
                    ReleaseTitle = "Red",
                    Description = "A chart-topping pop/country album.",
                    ReleaseDate = new DateTime(2012, 10, 22),
                    CoverImagePath = "images/red_album.jpg"
                }
            };
            Releases.AddRange(releaseList);
            SaveChanges();

            var userId = regularUser.UserId;
            var release1 = releaseList[0];
            var release2 = releaseList[1];
            var release3 = releaseList[2];
            var release4 = releaseList[3];

            Songs.AddRange(
                new SongModel { ReleaseId = release1.ReleaseId, Title = "First Movement", FilePath = "audio/symphony5_first.mp3", UploadedByUserId = userId },
                new SongModel { ReleaseId = release1.ReleaseId, Title = "Second Movement", FilePath = "audio/symphony5_second.mp3", UploadedByUserId = userId },
                new SongModel { ReleaseId = release2.ReleaseId, Title = "One Love", FilePath = "audio/one_love.mp3", UploadedByUserId = userId },
                new SongModel { ReleaseId = release3.ReleaseId, Title = "Blue in Green", FilePath = "audio/blue_in_green.mp3", UploadedByUserId = userId },
                new SongModel { ReleaseId = release4.ReleaseId, Title = "Style", FilePath = "audio/style.mp3", UploadedByUserId = userId }
            );
            SaveChanges();

            Comments.AddRange(
                new CommentModel { SongId = 1, UserId = userId, CommentText = "Wonderful piece!", CommentDate = DateTime.Now },
                new CommentModel { SongId = 3, UserId = userId, CommentText = "Great beat!", CommentDate = DateTime.Now }
            );
            SaveChanges();
        }
    }
}