using Microsoft.AspNetCore.Mvc;

namespace StudentManagementSystem.Controllers
{
    public class LoginController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Index(string username, string password)
        {
            // 🔥 Get current password from session OR default
            string currentPassword = HttpContext.Session.GetString("Password") ?? "admin123";

            if (username == "admin" && password == currentPassword)
            {
                HttpContext.Session.SetString("User", "admin");
                return RedirectToAction("Index", "Dashboard");
            }

            ViewBag.Error = "Invalid username or password";
            return View();
        }

        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Index");
        }
    }
}