using Microsoft.AspNetCore.Mvc;
using P_0011_PassData_View_Controller_Using_Model.Models;

namespace P_0011_PassData_View_Controller_Using_Model.Controllers
{
    public class RegistrationController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }

        public IActionResult RegistrationForm(RegistrationViewModel data)
        {
            ViewBag.username = data.Username;
            ViewBag.email = data.Email;
            ViewBag.gender = data.Gender;
            ViewBag.age = data.Age;
            return View();
        }
    }
}
