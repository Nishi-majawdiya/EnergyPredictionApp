using Microsoft.AspNetCore.Mvc;

namespace EnergyPredictionApp.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Dashboard()
        
   
        {
            var user = HttpContext.Session.GetString("UserEmail");

            if (user == null)
            {
                return RedirectToAction("Login", "Account");
            }

            return View();
        }
    }
}
