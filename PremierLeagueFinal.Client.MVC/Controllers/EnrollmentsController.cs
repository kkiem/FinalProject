using Microsoft.AspNetCore.Mvc;
using PremierLeagueFinal.Client.MVC.Models;
using PremierLeagueFinal.Client.MVC.Services;

namespace PremierLeagueFinal.Client.MVC.Controllers
{
    public class EnrollmentsController : Controller
    {
        private readonly ApiService _api;
        public EnrollmentsController(ApiService api) => _api = api;

        public async Task<IActionResult> Index(int? filterClubId, int? filterCompId)
        {
            var vm = new EnrollmentsPageViewModel
            {
                FilterClubId = filterClubId,
                FilterCompId = filterCompId
            };
            try
            {
                vm.Clubs = await _api.GetClubsAsync();
                vm.Competitions = await _api.GetCompetitionsAsync();

                if (filterClubId.HasValue)
                    vm.Enrollments = await _api.GetEnrollmentsByClubAsync(filterClubId.Value);
                else if (filterCompId.HasValue)
                    vm.Enrollments = await _api.GetEnrollmentsByCompetitionAsync(filterCompId.Value);
                else
                    vm.Enrollments = await _api.GetAllEnrollmentsAsync();
            }
            catch (Exception ex)
            {
                TempData["Error"] = $"Could not load enrollments: {ex.Message}";
            }
            return View(vm);
        }

        [HttpPost]
        public async Task<IActionResult> Enroll(int clubId, int competitionId)
        {
            try
            {
                var (ok, msg) = await _api.EnrollClubAsync(clubId, competitionId);
                TempData[ok ? "Success" : "Error"] = msg;
            }
            catch (Exception ex)
            {
                TempData["Error"] = $"Enrollment failed: {ex.Message}";
            }
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        public async Task<IActionResult> Unenroll(int clubId, int competitionId)
        {
            try
            {
                await _api.UnenrollClubAsync(clubId, competitionId);
                TempData["Success"] = "Club unenrolled successfully.";
            }
            catch (Exception ex)
            {
                TempData["Error"] = $"Unenroll failed: {ex.Message}";
            }
            return RedirectToAction(nameof(Index));
        }
    }
}
