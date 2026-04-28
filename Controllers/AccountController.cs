using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using OnlineBookMS.Data;
using OnlineBookMS.Models;
using OnlineBookMS.ViewModels;
using System.Security.Cryptography;
using System.Text;

namespace OnlineBookMS.Controllers
{
    public class AccountController : Controller
    {
        private readonly AppDbContext _db;

        public AccountController(AppDbContext db)
        {
            _db = db;
        }

        // MD5 加密工具方法
        private static string MD5Hash(string input)
        {
            var bytes = MD5.HashData(Encoding.UTF8.GetBytes(input));
            return Convert.ToHexString(bytes).ToLower();
        }

        // ===== 注册 =====
        [HttpGet]
        public IActionResult Register() => View();

        [HttpPost]
        public async Task<IActionResult> Register(RegisterViewModel model)
        {
            if (!ModelState.IsValid) return View(model);

            // 检查用户名是否重复
            if (await _db.Users.AnyAsync(u => u.UserName == model.UserName))
            {
                ModelState.AddModelError("UserName", "用户名已存在");
                return View(model);
            }

            // 检查邮箱是否重复
            if (await _db.Users.AnyAsync(u => u.Email == model.Email))
            {
                ModelState.AddModelError("Email", "该邮箱已被注册");
                return View(model);
            }

            var user = new User
            {
                UserName = model.UserName,
                Email = model.Email,
                PasswordHash = MD5Hash(model.Password),
                NickName = model.UserName,
                Role = "User"
            };

            _db.Users.Add(user);
            await _db.SaveChangesAsync();

            TempData["Success"] = "注册成功，请登录！";
            return RedirectToAction("Login");
        }

        // ===== 登录 =====
        [HttpGet]
        public IActionResult Login() => View();

        [HttpPost]
        public async Task<IActionResult> Login(LoginViewModel model)
        {
            if (!ModelState.IsValid) return View(model);

            var user = await _db.Users.FirstOrDefaultAsync(u =>
                u.UserName == model.UserName &&
                u.PasswordHash == MD5Hash(model.Password));

            if (user == null)
            {
                ModelState.AddModelError("", "用户名或密码不正确");
                return View(model);
            }

            // 写入 Session
            HttpContext.Session.SetInt32("UserId", user.Id);
            HttpContext.Session.SetString("UserName", user.UserName);
            HttpContext.Session.SetString("NickName", user.NickName ?? user.UserName);
            HttpContext.Session.SetString("Role", user.Role);

            // 记住我：写 Cookie（7天）
            if (model.RememberMe)
            {
                Response.Cookies.Append("RememberUser", user.UserName, new CookieOptions
                {
                    Expires = DateTimeOffset.Now.AddDays(7),
                    HttpOnly = true
                });
            }

            return RedirectToAction("Index", "Home");
        }

        // ===== 退出 =====
        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            Response.Cookies.Delete("RememberUser");
            return RedirectToAction("Login");
        }
    }
}