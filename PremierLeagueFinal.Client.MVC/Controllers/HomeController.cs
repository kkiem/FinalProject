using Microsoft.AspNetCore.Mvc;
using PremierLeagueFinal.Client.MVC.Models;
using PremierLeagueFinal.Client.MVC.Services;

namespace PremierLeagueFinal.Client.MVC.Controllers
{
    public class HomeController : Controller
    {
        private readonly ApiService _api;
        private readonly UiSettings _settings;

        public HomeController(ApiService api, UiSettings settings)
        {
            _api = api;
            _settings = settings;
        }

        public async Task<IActionResult> Index()
        {
            var vm = new DashboardViewModel();
            try
            {
                var clubs = await _api.GetClubsAsync();
                var comps = await _api.GetCompetitionsAsync();
                var enrollments = await _api.GetAllEnrollmentsAsync();
                var regions = await _api.GetRegionsAsync();
                var configs = await _api.GetConfigsAsync();

                var titleCfg = configs.FirstOrDefault(c => c.ConfigKey == "AppTitle");
                if (titleCfg != null) _settings.AppTitle = titleCfg.ConfigValue;

                vm.ClubCount = clubs.Count;
                vm.CompetitionCount = comps.Count;
                vm.EnrollmentCount = enrollments.Count;
                vm.RegionCount = regions.Count;
                vm.Configs = configs;
            }
            catch (Exception ex)
            {
                TempData["Error"] = $"Cannot reach Web API at {_api.BaseUrl}: {ex.Message}";
            }
            return View(vm);
        }

        public async Task<IActionResult> LookupConfig()
        {
            var vm = new LookupConfigViewModel();
            try
            {
                vm.Regions = await _api.GetRegionsAsync();
                vm.Configs = await _api.GetConfigsAsync();
            }
            catch (Exception ex)
            {
                TempData["Error"] = $"Failed to load lookup/config tables: {ex.Message}";
            }
            return View(vm);
        }

        public IActionResult Settings()
        {
            ViewBag.ApiBaseUrl = _api.BaseUrl;
            return View(_settings);
        }

        [HttpPost]
        public IActionResult SaveSettings(bool darkMode, bool askBeforeDelete)
        {
            _settings.DarkMode = darkMode;
            _settings.AskBeforeDelete = askBeforeDelete;
            TempData["Success"] = "Settings updated.";
            return RedirectToAction(nameof(Settings));
        }
    }
}
