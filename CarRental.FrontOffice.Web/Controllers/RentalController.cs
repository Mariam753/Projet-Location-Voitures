using Microsoft.AspNetCore.Mvc;
using CarRental.Data.Repositories;
using CarRental.Data.Services;
using CarRental.Domain.Entities;
using CarRental.Domain.Enums;
using CarRental.FrontOffice.Web.Models;

namespace CarRental.FrontOffice.Web.Controllers
{
    public class RentalController : Controller
    {
        private readonly VehicleRepository _vehicleRepository;
        private readonly RentalRepository _rentalRepository;
        private readonly ClientRepository _clientRepository;
        private readonly IQRCodeService _qrCodeService;
        private readonly IPdfService _pdfService;
        private readonly IEmailService _emailService;

        public RentalController(
            VehicleRepository vehicleRepository,
            RentalRepository rentalRepository,
            ClientRepository clientRepository,
            IQRCodeService qrCodeService,
            IPdfService pdfService,
            IEmailService emailService)
        {
            _vehicleRepository = vehicleRepository;
            _rentalRepository = rentalRepository;
            _clientRepository = clientRepository;
            _qrCodeService = qrCodeService;
            _pdfService = pdfService;
            _emailService = emailService;
        }

        [HttpGet]
        public async Task<IActionResult> Book(int vehicleId)
        {
            var clientId = HttpContext.Session.GetInt32("ClientId");
            if (clientId == null)
            {
                TempData["Warning"] = "Veuillez vous connecter pour réserver";
                return RedirectToAction("Login", "Account", new { returnUrl = $"/Rental/Book/{vehicleId}" });
            }

            var vehicle = await _vehicleRepository.GetVehicleWithDetailsAsync(vehicleId);
            if (vehicle == null || !vehicle.IsAvailable)
            {
                TempData["Error"] = "Ce véhicule n'est pas disponible";
                return RedirectToAction("Index", "Home");
            }

            var model = new BookingViewModel
            {
                VehicleId = vehicleId,
                Vehicle = vehicle
            };

            return View(model);
        }

        [HttpPost]
        public async Task<IActionResult> Book(BookingViewModel model)
        {
            var clientId = HttpContext.Session.GetInt32("ClientId");
            if (clientId == null)
                return RedirectToAction("Login", "Account");

            if (!ModelState.IsValid)
            {
                model.Vehicle = await _vehicleRepository.GetByIdAsync(model.VehicleId);
                return View(model);
            }

            if (model.EndDate <= model.StartDate)
            {
                ModelState.AddModelError("EndDate", "La date de fin doit être après la date de début");
                model.Vehicle = await _vehicleRepository.GetByIdAsync(model.VehicleId);
                return View(model);
            }

            var isAvailable = await _rentalRepository.IsVehicleAvailableAsync(
                model.VehicleId, model.StartDate, model.EndDate);

            if (!isAvailable)
            {
                ModelState.AddModelError("", "Ce véhicule n'est pas disponible pour ces dates");
                model.Vehicle = await _vehicleRepository.GetByIdAsync(model.VehicleId);
                return View(model);
            }

            var vehicle = await _vehicleRepository.GetByIdAsync(model.VehicleId);
            var client = await _clientRepository.GetByIdAsync(clientId.Value);
            var days = (model.EndDate - model.StartDate).Days;
            var totalAmount = days * vehicle.DailyRate;

            var rental = new Rental
            {
                ClientId = clientId.Value,
                VehicleId = model.VehicleId,
                StartDate = model.StartDate,
                EndDate = model.EndDate,
                TotalAmount = totalAmount,
                Status = RentalStatus.Pending,
                Notes = model.Notes,
                CreatedDate = DateTime.Now
            };

            // Générer QR Code
            var qrContent = $"RENTAL-{DateTime.Now.Ticks}-{clientId}-{model.VehicleId}";
            rental.QRCode = _qrCodeService.GenerateQRCode(qrContent);

            await _rentalRepository.AddAsync(rental);

            // Envoyer email de confirmation
            try
            {
                await _emailService.SendRentalConfirmationAsync(
                    client.Email,
                    client.FullName,
                    vehicle.FullName,
                    rental.StartDate,
                    rental.EndDate
                );
            }
            catch
            {
                // Log l'erreur mais continue
            }

            TempData["Success"] = "Réservation effectuée avec succès!";
            return RedirectToAction("Confirmation", new { id = rental.RentalId });
        }

        public async Task<IActionResult> Confirmation(int id)
        {
            var clientId = HttpContext.Session.GetInt32("ClientId");
            if (clientId == null)
                return RedirectToAction("Login", "Account");

            var rental = await _rentalRepository.GetRentalWithDetailsAsync(id);
            if (rental == null || rental.ClientId != clientId.Value)
                return NotFound();

            return View(rental);
        }

        public async Task<IActionResult> DownloadReceipt(int id)
        {
            var clientId = HttpContext.Session.GetInt32("ClientId");
            if (clientId == null)
                return RedirectToAction("Login", "Account");

            var rental = await _rentalRepository.GetRentalWithDetailsAsync(id);
            if (rental == null || rental.ClientId != clientId.Value)
                return NotFound();

            var pdfBytes = _pdfService.GenerateRentalReceipt(rental);
            return File(pdfBytes, "application/pdf", $"Reservation-{id}.pdf");
        }

        public async Task<IActionResult> MyRentals()
        {
            var clientId = HttpContext.Session.GetInt32("ClientId");
            if (clientId == null)
                return RedirectToAction("Login", "Account");

            var rentals = await _rentalRepository.GetRentalsByClientAsync(clientId.Value);
            return View(rentals);
        }

        public async Task<IActionResult> Details(int id)
        {
            var clientId = HttpContext.Session.GetInt32("ClientId");
            if (clientId == null)
                return RedirectToAction("Login", "Account");

            var rental = await _rentalRepository.GetRentalWithDetailsAsync(id);
            if (rental == null || rental.ClientId != clientId.Value)
                return NotFound();

            return View(rental);
        }
    }
}