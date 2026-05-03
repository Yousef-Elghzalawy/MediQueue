using MediQueue.BL;
using MediQueue.Models;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace MediQueue.Controllers
{
    public class HomeController : Controller
    {
        private readonly IUserService _userService;
        private readonly IClinicService _clinicService;

        public HomeController(IUserService userService, IClinicService clinicService)
        {
            _userService = userService;
            _clinicService = clinicService;
        }

        public async Task<IActionResult> Index()
        {
            var doctors = await _userService.GetAllDoctorsAsync();
            var clinics = await _clinicService.GetAllClinicsAsync();
            
            // Pass data to View as JSON so our frontend JS can use it easily
            var options = new JsonSerializerOptions { ReferenceHandler = ReferenceHandler.IgnoreCycles };
            ViewData["DoctorsJson"] = JsonSerializer.Serialize(doctors, options);
            ViewData["ClinicsJson"] = JsonSerializer.Serialize(clinics, options);

            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
