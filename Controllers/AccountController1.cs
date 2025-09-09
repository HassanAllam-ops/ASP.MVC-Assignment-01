using Microsoft.AspNetCore.Mvc;

namespace ASP.MVC_Assignment_01.Controllers
{
    public class AccountController1 : Controller
    {
        public IActionResult SignIn()
        {
            return View();
        }
        public IActionResult Register()
        {
            return View();
        }

    }
}
