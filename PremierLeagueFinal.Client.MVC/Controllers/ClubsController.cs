using Microsoft.AspNetCore.Mvc;
using PremierLeagueFinal.Client.MVC.Models;
using PremierLeagueFinal.Client.MVC.Services;

namespace PremierLeagueFinal.Client.MVC.Controllers
{
    public class ClubsController : Controller
    {
        private readonly ApiService _api;
        public ClubsController(ApiService api) => _api = api;

        public async Task<IActionResult> Index(string? search, int? editId)
        {
            var vm = new ClubsPageViewModel { Search = search };
            try
            {
                vm.Regions = await _api.GetRegionsAsync();
                vm.Clubs = string.IsNullOrWhiteSpace(search)
                    ? await _api.GetClubsAsync()
                    : await _api.SearchClubsAsync(search.Trim());

                if (editId.HasValue)
                {
                    var found = vm.Clubs.FirstOrDefault(c => c.ClubID == editId.Value)
                                ?? await _api.GetClubByIdAsync(editId.Value);
                    if (found != null) vm.EditClub = found;
                }
            }
            catch (Exception ex)
            {
                TempData["Error"] = $"Could not load clubs: {ex.Message}";
            }
            return View(vm);
        }

        [HttpPost]
        public async Task<IActionResult> Save(ClubModel model)
        {
            if (string.IsNullOrWhiteSpace(model.ClubName) || string.IsNullOrWhiteSpace(model.City) || string.IsNullOrWhiteSpace(model.Stadium))
            {
                TempData["Error"] = "Club Name, City, and Stadium are required.";
                return RedirectToAction(nameof(Index));
            }

            try
            {
                if (model.ClubID > 0)
                {
                    await _api.UpdateClubAsync(model.ClubID, model);
                    TempData["Success"] = $"Updated {model.ClubName}.";
                }
                else
                {
                    await _api.AddClubAsync(model);
                    TempData["Success"] = $"Added {model.ClubName}.";
                }
            }
            catch (Exception ex)
            {
                TempData["Error"] = $"Save failed: {ex.Message}";
            }
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                await _api.DeleteClubAsync(id);
                TempData["Success"] = "Club deleted.";
            }
            catch (Exception ex)
            {
                TempData["Error"] = $"Delete failed: {ex.Message}";
            }
            return RedirectToAction(nameof(Index));
        }
    }
}
