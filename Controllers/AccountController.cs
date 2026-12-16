using Microsoft.AspNetCore.Mvc;

namespace StudentManagementSystem.Controllers
{
    public class AccountController : Controller
    {
        public IActionResult ChangePassword()
        {
            if (HttpContext.Session.GetString("User") == null)
            {
                return RedirectToAction("Index", "Login");
            }

            return View();
        }

        [HttpPost]
        public IActionResult ChangePassword(string oldPassword, string newPassword)
        {
            string currentPassword = HttpContext.Session.GetString("Password") ?? "admin123";

            if (oldPassword != currentPassword)
            {
                ViewBag.Message = "Old password incorrect";
                return View();
            }

            // 🔥 Replace old password
            HttpContext.Session.SetString("Password", newPassword);

            ViewBag.Message = "Password changed successfully";

            return View();
        }
    }
}