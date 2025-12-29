using Microsoft.AspNetCore.Mvc;
using Strongly_Typed_Html_Helper_MVC_App.Models;

namespace Strongly_Typed_Html_Helper_MVC_App.Controllers
{
    public class AdminController : Controller
    {
        public IActionResult Index()
        {
            Login login= new Login() { UserName="Admin", Password="password123" };
            return View(login);
        }
        public IActionResult Login(Login log)
        {
            return View(log);
        }
    }
}
