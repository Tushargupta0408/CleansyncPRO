    using System.Diagnostics;
    using Microsoft.AspNetCore.Mvc;
    using CleanSync.WebApp.Models;
    using Microsoft.AspNetCore.Identity.Data;

    namespace CleanSync.WebApp.Controllers;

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
        
        [HttpGet("MainRegister")]
        public IActionResult MainRegister()
        {
            return View();
        }
        
        [HttpGet("login")]
        public IActionResult login()
        {
            return View();
        }
        [HttpGet("sample")]
        public IActionResult sample()
        {
            return View();
        }
        [HttpGet("house-cleaning")]


        public IActionResult HouseCleaning()
        {
            return View();
        }
        public IActionResult OfficeCleaning()
        {
            return View();
        }
        public IActionResult CommercialCleaning()
        {
            return View();
        }
        public IActionResult ResidentialCleaning()
        {
            return View();
        }
        public IActionResult Window()
        {
            return View();
        }
        public IActionResult CarpetCleaning()
        {
            return View();
        }
        public IActionResult Floor()
        {
            return View();
        }

        
        public IActionResult Car()
        {
            return View();
        }

        public IActionResult Pricing()
        {
            return View();
        }

        public IActionResult PricingCalculator()
        {
            return View();
        }

        public IActionResult About()
        {
            return View();
        }

        public IActionResult Contact()
        {
            return View();
        }
        public IActionResult layoutfluid()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }