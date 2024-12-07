using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using WebAppBuilder.AspNetCore.TestWeb.Models;

namespace WebAppBuilder.AspNetCore.TestWeb.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;

        public HomeController(ILogger<HomeController> logger)
        {
            _logger = logger;
        }

        public IActionResult Index()
        {
            var indexModel = new IndexModel { ViewModels = FormsController.ViewModels.Keys.Select(viewModelTypeName => viewModelTypeName.Replace("ViewModel", "")).ToArray() };
            return View(indexModel);
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
