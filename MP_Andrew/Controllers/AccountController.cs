using Microsoft.AspNetCore.Mvc;
using MP_Andrew.Models;
using MP_Andrew.Services;

namespace MP_Andrew.Controllers
{
    public class AccountController : Controller
    {
        private readonly IAccountService accServ;

        public AccountController(IAccountService accService)
        {
            accServ = accService;
        }

        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(LoginModel model)
        {
            if (!ModelState.IsValid)
                return View(model);
            var user = await accServ.ValidateUser(model);
            if (user == null)
            {
                ModelState.AddModelError("", "Incorrect login or password");
                return View(model);
            }
            HttpContext.Session.SetInt32("UserId", user.UserId);
            HttpContext.Session.SetString("UserNickname", user.UserNickname);
            HttpContext.Session.SetString("RoleTitle", user.Role?.RoleTitle ?? "");
            return RedirectToAction("Index", "Home");
        }


        public IActionResult Register()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Register(RegisterModel model)
        {
            if (!ModelState.IsValid) return View(model);

            try
            {
                await accServ.RegisterUser(model);
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", ex.Message);
                return View(model);
            }
            return RedirectToAction("Login");
        }

        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Index", "Home");
        }
    }
}