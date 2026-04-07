using Microsoft.AspNetCore.Mvc;
using EnergyPredictionApp.Services;
using EnergyPredictionApp.Models;

namespace EnergyPredictionApp.Controllers
{
    public class PredictionController : Controller
    {
        private readonly MLService _mlService;

        public PredictionController(MLService mlService)
        {
            _mlService = mlService;
        }

        [HttpPost]
        public IActionResult Predict(float Temperature, float Hour, float DayOfWeek, float Appliances)
        {
            var input = new EnergyInput
            {
                Temperature = Temperature,
                Hour = Hour,
                DayOfWeek = DayOfWeek,
                Appliances = Appliances
            };

            // ✅ Real prediction
            var result = _mlService.Predict(input);

            ViewBag.Result = result;

            return View("~/Views/Home/Dashboard.cshtml");
        }
    }
}