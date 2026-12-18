
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;
using System.Security.Claims;
using VeterinaryClinicSystem.Models;
using VeterinaryClinicSystem.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;

namespace VeterinaryClinicSystem.Controllers
{
    public class HomeController : Controller
    {
        private readonly IServiceCatalogService _serviceCatalogService;
        private readonly IVeterinarianManagementService _veterinarianManagementService;

        public HomeController(
            IServiceCatalogService serviceCatalogService,
            IVeterinarianManagementService veterinarianManagementService)
        {
            _serviceCatalogService = serviceCatalogService;
            _veterinarianManagementService = veterinarianManagementService;
        }

        public async Task<IActionResult> Index()
        {
            var services = await _serviceCatalogService.GetActiveAsync();

            if (User.IsInRole("Veterinarian"))
            {
                var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

                if (!string.IsNullOrEmpty(userId))
                {
                    ViewBag.MyServices =
                        await _veterinarianManagementService.GetMyServicesAsync(userId);
                }
            }

            return View(services);
        }

        [Authorize(Roles = "Veterinarian")]
        public async Task<IActionResult> MyServices()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (string.IsNullOrEmpty(userId))
                return Forbid();

            var services = await _veterinarianManagementService
                .GetMyServicesAsync(userId);

            return View(services);
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel
            {
                RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier
            });
        }
    }
}
