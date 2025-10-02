using Microsoft.AspNetCore.Mvc;

namespace dotnet_mvc_first_app.Controllers
{
    public class LoginController : Controller
    {
        public IActionResult Index()
        {
            // Halaman login
            return View();
        }

        [HttpPost]
        public IActionResult Index(string username, string password)
        {
            // Dummy login check (sementara)
            if (username == "admin" && password == "123")
            {
                return RedirectToAction("Index", "Home"); // masuk ke home kalau sukses
            }

            ViewBag.Error = "Username atau Password salah!";
            return View();
        }
    }
}
