using DUTCore.Models;
using DUTCore.Models.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using Microsoft.AspNetCore.Authentication;

using System.Security.Claims;


namespace DUTCore.Controllers
{
    public class AccountController : BaseController
    {
        private readonly ApplicationDbContext db;

        public AccountController(ApplicationDbContext context) : base(context)
        {
            db = context;
        }

        // GET: Account/Register
        public IActionResult Register()
        {
            if (IsUserLoggedIn())
            {
                return RedirectToAction("Index", "Home");
            }
            return View();
        }

        // POST: Account/Register
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Register(RegisterViewModel model)
        {
            if (IsUserLoggedIn())
            {
                return RedirectToAction("Index", "Home");
            }

            if (ModelState.IsValid)
            {
                if (db.Users.Any(u => u.Username == model.Username))
                {
                    ModelState.AddModelError("Username", "Tên đăng nhập đã tồn tại");
                    return View(model);
                }

                if (db.Users.Any(u => u.Email == model.Email))
                {
                    ModelState.AddModelError("Email", "Email đã tồn tại");
                    return View(model);
                }

                var user = new User
                {
                    FullName = model.FullName,
                    DateOfBirth = model.DateOfBirth,
                    PhoneNumber = model.PhoneNumber,
                    Email = model.Email,
                    Username = model.Username,
                    Password = model.Password,
                    IsAdmin = !db.Users.Any()
                };

                db.Users.Add(user);
                db.SaveChanges();

                SetSuccessMessage("Đăng ký thành công. Vui lòng đăng nhập.");
                return RedirectToAction("Login");
            }

            return View(model);
        }

        // GET: Account/Login
        public IActionResult Login()
        {
            if (IsUserLoggedIn())
            {
                return RedirectToAction("Index", "Home");
            }
            return View();
        }

        // POST: Account/Login
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(LoginViewModel model)
        {
            if (IsUserLoggedIn())
            {
                return RedirectToAction("Index", "Home");
            }

            if (ModelState.IsValid)
            {
                var user = db.Users.FirstOrDefault(u => u.Username == model.Username && u.Password == model.Password);
                if (user != null)
                {
                    // Session (vẫn giữ)
                    HttpContext.Session.SetInt32("UserId", user.UserId);
                    HttpContext.Session.SetString("Username", user.Username);
                    HttpContext.Session.SetString("FullName", user.FullName);
                    HttpContext.Session.SetString("IsAdmin", user.IsAdmin.ToString().ToLower());

                    // Claims
                    var claims = new List<Claim>
                    {
                        new Claim(ClaimTypes.Name, user.Username),
                        new Claim("FullName", user.FullName),
                        new Claim("IsAdmin", user.IsAdmin.ToString().ToLower())
                    };

                    var identity = new ClaimsIdentity(claims, "MyCookieAuth");
                    var principal = new ClaimsPrincipal(identity);

                    await HttpContext.SignInAsync("MyCookieAuth", principal);

                    SetSuccessMessage($"Chào mừng, {user.FullName}!");
                    return RedirectToAction("Index", "Home");
                }

                ModelState.AddModelError("", "Tên đăng nhập hoặc mật khẩu không đúng");
            }

            return View(model);
        }

        // GET: Account/Logout
                public async Task<IActionResult> Logout()
        {
            HttpContext.Session.Clear();
            await HttpContext.SignOutAsync("MyCookieAuth");
            SetSuccessMessage("Đăng xuất thành công.");
            return RedirectToAction("Index", "Home");
        }


        // GET: Account/Profile
        [Authorize]
        public IActionResult Profile()
        {
            int userId = GetCurrentUserId();
            var user = db.Users.Include(u => u.Enrollments).ThenInclude(e => e.Course)
                               .FirstOrDefault(u => u.UserId == userId);
            if (user == null)
            {
                return NotFound();
            }

            return View(user);
        }

        // GET: Account/Edit
        [Authorize]
        public IActionResult Edit()
        {
            int userId = GetCurrentUserId();
            var user = db.Users.Find(userId);
            if (user == null)
            {
                return NotFound();
            }

            var model = new EditProfileViewModel
            {
                UserId = user.UserId,
                FullName = user.FullName,
                Email = user.Email,
                PhoneNumber = user.PhoneNumber,
                DateOfBirth = user.DateOfBirth
            };

            return View(model);
        }

        // POST: Account/Edit
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize]
        public IActionResult Edit(EditProfileViewModel model)
        {
            if (ModelState.IsValid)
            {
                int userId = GetCurrentUserId();
                var user = db.Users.Find(userId);
                if (user == null)
                {
                    return NotFound();
                }

                var emailExists = db.Users.Any(u => u.Email == model.Email && u.UserId != userId);
                if (emailExists)
                {
                    ModelState.AddModelError("Email", "Email đã tồn tại");
                    return View(model);
                }

                user.FullName = model.FullName;
                user.Email = model.Email;
                user.PhoneNumber = model.PhoneNumber;
                user.DateOfBirth = model.DateOfBirth;

                db.SaveChanges();
                SetSuccessMessage("Cập nhật thông tin cá nhân thành công.");
                return RedirectToAction("Profile");
            }

            return View(model);
        }

        // GET: Account/ChangePassword
        [Authorize]
        public IActionResult ChangePassword()
        {
            return View();
        }

        // POST: Account/ChangePassword
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize]
        public IActionResult ChangePassword(ChangePasswordViewModel model)
        {
            if (ModelState.IsValid)
            {
                int userId = GetCurrentUserId();
                var user = db.Users.Find(userId);
                if (user == null)
                {
                    return NotFound();
                }

                if (user.Password != model.CurrentPassword)
                {
                    ModelState.AddModelError("CurrentPassword", "Mật khẩu hiện tại không đúng");
                    return View(model);
                }

                user.Password = model.NewPassword;
                db.SaveChanges();

                SetSuccessMessage("Đổi mật khẩu thành công.");
                return RedirectToAction("Profile");
            }

            return View(model);
        }
    }
}
