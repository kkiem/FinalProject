using System;
using System.Collections.Generic;
using System.Net;
using System.Net.Http;
using System.Net.Http.Json;
using System.Threading.Tasks;
using PremierLeagueFinal.Client.WinForms.Models;

namespace PremierLeagueFinal.Client.WinForms.Services
{
    // Handles all HTTP calls to PremierLeagueFinal.Services (no direct DB access)
    public class ApiClient
    {
        private readonly HttpClient _http;
        public string BaseUrl { get; }

        public ApiClient(string baseUrl = "http://localhost:5000/")
        {
            BaseUrl = baseUrl.EndsWith("/") ? baseUrl : baseUrl + "/";
            _http = new HttpClient
            {
                BaseAddress = new Uri(BaseUrl),
                Timeout = TimeSpan.FromSeconds(10)
            };
        }

        // ==================== CLUBS ====================
        public async Task<List<ClubModel>> GetClubsAsync() =>
            await _http.GetFromJsonAsync<List<ClubModel>>("api/clubs") ?? new();

        public async Task<List<ClubModel>> SearchClubsAsync(string keyword) =>
            await _http.GetFromJsonAsync<List<ClubModel>>($"api/clubs/search?keyword={Uri.EscapeDataString(keyword)}") ?? new();

        public async Task AddClubAsync(ClubModel club)
        {
            var resp = await _http.PostAsJsonAsync("api/clubs", club);
            resp.EnsureSuccessStatusCode();
        }

        public async Task UpdateClubAsync(int id, ClubModel club)
        {
            var resp = await _http.PutAsJsonAsync($"api/clubs/{id}", club);
            resp.EnsureSuccessStatusCode();
        }

        public async Task DeleteClubAsync(int id)
        {
            var resp = await _http.DeleteAsync($"api/clubs/{id}");
            resp.EnsureSuccessStatusCode();
        }

        // ==================== COMPETITIONS ====================
        public async Task<List<CompetitionModel>> GetCompetitionsAsync() =>
            await _http.GetFromJsonAsync<List<CompetitionModel>>("api/competitions") ?? new();

        public async Task<List<CompetitionModel>> SearchCompetitionsAsync(string keyword) =>
            await _http.GetFromJsonAsync<List<CompetitionModel>>($"api/competitions/search?keyword={Uri.EscapeDataString(keyword)}") ?? new();

        public async Task AddCompetitionAsync(CompetitionModel comp)
        {
            var resp = await _http.PostAsJsonAsync("api/competitions", comp);
            resp.EnsureSuccessStatusCode();
        }

        public async Task UpdateCompetitionAsync(int id, CompetitionModel comp)
        {
            var resp = await _http.PutAsJsonAsync($"api/competitions/{id}", comp);
            resp.EnsureSuccessStatusCode();
        }

        public async Task DeleteCompetitionAsync(int id)
        {
            var resp = await _http.DeleteAsync($"api/competitions/{id}");
            resp.EnsureSuccessStatusCode();
        }

        // ==================== ENROLLMENTS (CROSSOVER) ====================
        public async Task<List<EnrollmentModel>> GetAllEnrollmentsAsync() =>
            await _http.GetFromJsonAsync<List<EnrollmentModel>>("api/enrollments") ?? new();

        public async Task<List<EnrollmentModel>> GetEnrollmentsByClubAsync(int clubId) =>
            await _http.GetFromJsonAsync<List<EnrollmentModel>>($"api/enrollments/club/{clubId}") ?? new();

        public async Task<List<EnrollmentModel>> GetEnrollmentsByCompetitionAsync(int competitionId) =>
            await _http.GetFromJsonAsync<List<EnrollmentModel>>($"api/enrollments/competition/{competitionId}") ?? new();

        public async Task<(bool Success, string Message)> EnrollClubAsync(int clubId, int competitionId)
        {
            var resp = await _http.PostAsJsonAsync("api/enrollments", new EnrollmentRequest
            {
                ClubID = clubId,
                CompetitionID = competitionId
            });

            if (resp.StatusCode == HttpStatusCode.Conflict)
                return (false, "That club is already enrolled in the selected competition.");

            resp.EnsureSuccessStatusCode();
            return (true, "Club enrolled successfully.");
        }

        public async Task UnenrollClubAsync(int clubId, int competitionId)
        {
            var resp = await _http.DeleteAsync($"api/enrollments?clubId={clubId}&competitionId={competitionId}");
            resp.EnsureSuccessStatusCode();
        }

        // ==================== LOOKUP & CONFIG (READ-ONLY) ====================
        public async Task<List<RegionModel>> GetRegionsAsync() =>
            await _http.GetFromJsonAsync<List<RegionModel>>("api/regions") ?? new();

        public async Task<List<AppConfigModel>> GetConfigsAsync() =>
            await _http.GetFromJsonAsync<List<AppConfigModel>>("api/configs") ?? new();
    }
}
