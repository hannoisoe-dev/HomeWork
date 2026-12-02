using Microsoft.AspNetCore.Mvc;

namespace HomeWork.MVC.App.Controllers
{
    public class LoginController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }

         


    }

    public class LoginRequestModel
    {
        public string UserName { get; set; }

        public string Password { get; set; }
    }
}
