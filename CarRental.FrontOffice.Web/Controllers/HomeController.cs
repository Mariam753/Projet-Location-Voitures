using Microsoft.AspNetCore.Mvc;
using CarRental.Data.Repositories;
using CarRental.FrontOffice.Web.Models;

namespace CarRental.FrontOffice.Web.Controllers
{
    public class HomeController : Controller
    {
        private readonly VehicleRepository _vehicleRepository;
        private readonly VehicleTypeRepository _vehicleTypeRepository;

        public HomeController(VehicleRepository vehicleRepository, VehicleTypeRepository vehicleTypeRepository)
        {
            _vehicleRepository = vehicleRepository;
            _vehicleTypeRepository = vehicleTypeRepository;
        }

        public async Task<IActionResult> Index()
        {
            var vehicles = await _vehicleRepository.GetAvailableVehiclesAsync();
            return View(vehicles);
        }

        public async Task<IActionResult> Search(VehicleSearchViewModel model)
        {
            var vehicles = await _vehicleRepository.GetAvailableVehiclesAsync();

            if (model.VehicleTypeId.HasValue)
            {
                vehicles = vehicles.Where(v => v.VehicleTypeId == model.VehicleTypeId.Value);
            }

            if (model.MaxPrice.HasValue)
            {
                vehicles = vehicles.Where(v => v.DailyRate <= model.MaxPrice.Value);
            }

            model.Results = vehicles.ToList();
            ViewBag.VehicleTypes = await _vehicleTypeRepository.GetAllAsync();

            return View(model);
        }

        public IActionResult About()
        {
            return View();
        }

        [HttpGet]
        public IActionResult Contact()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Contact(ContactViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            // Ici vous pouvez envoyer un email
            TempData["Success"] = "Votre message a été envoyé avec succès!";
            return RedirectToAction("Contact");
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View();
        }
    }
}
