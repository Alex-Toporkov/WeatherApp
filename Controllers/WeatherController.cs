using System;
using System.Threading.Tasks;
using System.Web.Mvc;
using WeatherApp.Models;

namespace WeatherApp.Controllers
{
    public class WeatherController : Controller
    {
        private readonly WeatherService _weatherService;

        public WeatherController()
        {
            _weatherService = new WeatherService();
        }

        public async Task<ActionResult> Index()
        {
            try
            {
                var forecastData = await _weatherService.GetForecastAsync();

                if (forecastData == null)
                {
                    ViewBag.Error = "Не удалось получить данные о погоде.";
                    return View();
                }

                return View(forecastData);
            }
            catch (Exception ex)
            {
                ViewBag.Error = $"Ошибка: {ex.Message}";
                return View();
            }
        }

        public async Task<ActionResult> Retry()
        {
            return await Index();
        }
    }
}