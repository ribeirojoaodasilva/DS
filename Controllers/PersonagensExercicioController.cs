using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using RpgApi.Models;
using RpgApi.Models.Enuns;
using Microsoft.Extensions.Logging;



namespace RpgApi.Controllers
{
    [Route("[controller]")]
    public class PersonagensExercicioController : Controller
    {
        private readonly ILogger<PersonagensExercicioController> _logger;

        public PersonagensExercicioController(ILogger<PersonagensExercicioController> logger)
        {
            _logger = logger;
        }

        public IActionResult Index()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View("Error!");
        }
    }
}