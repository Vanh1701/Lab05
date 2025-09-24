using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;
using Lab05.Models;
using Microsoft.Build.Framework;
using Microsoft.Extensions.Logging;
using System.Web.Mvc;
using Google.Protobuf.WellKnownTypes;

namespace Lab05.Controllers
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
            return View();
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