using Microsoft.AspNetCore.Mvc;

namespace ASP.MVC_Assignment_01.Controllers
{
    public class MoviesController : Controller
    {
        [NonAction] // This method will not be treated as an action method
        public void DleteMovie()
        {
        }

        public string Index()
        {
            return "Hello from Movies Controller";
        }

        #region Example 01
        //[HttpGet] // Attribute Routing for GET request to /Movies/Details/{id} making by default
        //public ContentResult GetMovie(int? id , string name)
        //{
        //    ContentResult result = new ContentResult();
        //    result.ContentType = "text/html";
        //    result.Content = $"Movie Id: {id}</br>, Movie Name: {name}";
        //    return result;
        //    //return $"Movie Id: {id}, Movie Name: {name}";
        //}
        #endregion

        [HttpGet]
        public IActionResult GetMovie(int? id, string name)
        {
            // Id = 0 => Bad Request
            // Id < 10 => Not Found
            // Id >= 10 => Movie 

            if (id == 0)
            {
                // return 400 Bad Request
                return BadRequest();
            }
            else if (id < 10)
            {
                // return 404 Not Found
                return NotFound();
            }
            else
            {
                // return 200 Ok
                return Content($"Movie Id: {id}, Movie Name: {name}");
            }

        }

        public IActionResult TestRedirect()
        {
            // return Redirect("https://www.google.com");
            return RedirectToAction("https://www.google.com");
        }
        [HttpPost]
        public IActionResult TestModelBinding([FromRoute]int Id , String Name)
        {
            return Content($"Hello {Name} , Your Id : {Id}");
            // cannot be test using the browser because it is a POST method
        }

        public IActionResult TestCollection(int[] arr)
        {
            return Content("Test");
        }

    }
}
