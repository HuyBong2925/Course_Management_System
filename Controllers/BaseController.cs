using DUTCore.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http;

namespace DUTCore.Controllers
{
    public abstract class BaseController : Controller
    {
        protected readonly ApplicationDbContext db;

        public BaseController(ApplicationDbContext context)
        {
            db = context;
        }

        protected bool IsUserAdmin()
        {
            // Ưu tiên đọc từ Claims (nếu đã login bằng Cookie)
            var claim = User?.Claims.FirstOrDefault(c => c.Type == "IsAdmin");
            if (claim != null)
            {
                return claim.Value == "true";
            }

            // Fallback: nếu vẫn dùng session
            return HttpContext.Session.GetString("IsAdmin") != null && (bool.TryParse(HttpContext.Session.GetString("IsAdmin")?.ToString(), out var isAdmin) && isAdmin);
        }

        protected bool IsUserLoggedIn()
        {
            return HttpContext.Session.GetInt32("UserId") != null;
        }

        protected int GetCurrentUserId()
        {
            return HttpContext.Session.GetInt32("UserId") ?? -1;
        }

        protected void SetSuccessMessage(string message)
        {
            TempData["SuccessMessage"] = message;
        }

        protected void SetErrorMessage(string message)
        {
            TempData["ErrorMessage"] = message;
        }
    }
}
