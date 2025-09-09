using ASP.MVC_Assignment_01.Models;
using Microsoft.AspNetCore.Mvc;

namespace ASP.MVC_Assignment_01.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {

            //return View("Allam" , new Movie()); // => View Named "Allam" with Model of Type "Movie
            //return View("Allam"); // => View Named "Allam"
            //return View(new Movie()); // => View Named "Index" with Model of Type "Movie
            //return View(); // => View Named "Index"
            return View(); 
        }

        public IActionResult Privacy()
        {
            return View();
        }

        public IActionResult AboutUs()
        {
                       return View();
        }

        public IActionResult ContactUs()
        {
            return View();
        }
    }
}
