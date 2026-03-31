using Microsoft.AspNetCore.Mvc;
using OnLineShop2026.Models;

namespace OnLineShop2026.Controllers
{
    public class UserController : Controller
    {
        public IActionResult Index()
        {
            var user = new User(
                fullName: "Иванов Иван Иванович",
                email: "ivanov@example.com"
            );
            return View(user);
        }
    }
}