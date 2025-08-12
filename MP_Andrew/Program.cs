using Microsoft.EntityFrameworkCore;
using MP_Andrew.Models;
using MP_Andrew.Repositories;
using MP_Andrew.Services;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddDistributedMemoryCache();
builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(30);
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
});

builder.Services.AddControllersWithViews();
builder.Services.AddDbContext<MusicPortalContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddScoped<IMusicPortalRepository, MusicPortalRepository>();
builder.Services.AddScoped<IHashService, HashService>();
builder.Services.AddScoped<IAccountService, AccountService>();
builder.Services.AddScoped<IMusicPortalService, MusicPortalService>();
builder.Services.AddScoped<IAdminService, AdminService>();
builder.Services.AddScoped<ICommentService, CommentService>();
builder.Services.AddScoped<IUserSongService, UserSongService>();

var app = builder.Build();
app.UseStaticFiles();
app.UseSession();
app.UseRouting();
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();