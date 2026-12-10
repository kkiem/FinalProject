using Microsoft.AspNetCore.Mvc;
using PremierLeagueFinal.Client.MVC.Models;
using PremierLeagueFinal.Client.MVC.Services;

namespace PremierLeagueFinal.Client.MVC.Controllers
{
    public class CompetitionsController : Controller
    {
        private readonly ApiService _api;
        public CompetitionsController(ApiService api) => _api = api;

        public async Task<IActionResult> Index(string? search, int? editId)
        {
            var vm = new CompetitionsPageViewModel { Search = search };
            try
            {
                vm.Competitions = string.IsNullOrWhiteSpace(search)
                    ? await _api.GetCompetitionsAsync()
                    : await _api.SearchCompetitionsAsync(search.Trim());

                if (editId.HasValue)
                {
                    var found = vm.Competitions.FirstOrDefault(c => c.CompetitionID == editId.Value)
                                ?? await _api.GetCompetitionByIdAsync(editId.Value);
                    if (found != null) vm.EditCompetition = found;
                }
            }
            catch (Exception ex)
            {
                TempData["Error"] = $"Could not load competitions: {ex.Message}";
            }
            return View(vm);
        }

        [HttpPost]
        public async Task<IActionResult> Save(CompetitionModel model)
        {
            if (string.IsNullOrWhiteSpace(model.CompetitionName) || string.IsNullOrWhiteSpace(model.Season) || string.IsNullOrWhiteSpace(model.Tier))
            {
                TempData["Error"] = "Competition Name, Season, and Tier are required.";
                return RedirectToAction(nameof(Index));
            }

            try
            {
                if (model.CompetitionID > 0)
                {
                    await _api.UpdateCompetitionAsync(model.CompetitionID, model);
                    TempData["Success"] = $"Updated {model.CompetitionName}.";
                }
                else
                {
                    await _api.AddCompetitionAsync(model);
                    TempData["Success"] = $"Added {model.CompetitionName}.";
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
                await _api.DeleteCompetitionAsync(id);
                TempData["Success"] = "Competition deleted.";
            }
            catch (Exception ex)
            {
                TempData["Error"] = $"Delete failed: {ex.Message}";
            }
            return RedirectToAction(nameof(Index));
        }
    }
}
