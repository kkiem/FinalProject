using PremierLeagueFinal.Services.Data;
using PremierLeagueFinal.Services.Models;

namespace PremierLeagueFinal.Services.Business
{
    // BUSINESS LAYER: Exposes all Data Layer operations to the Service Layer.
    public class PremierLeagueBusiness
    {
        private readonly PremierLeagueData _data;
        public PremierLeagueBusiness(PremierLeagueData data) => _data = data;

        public List<ClubDto> GetAllClubs() => _data.GetAllClubs();
        public ClubDto? GetClubById(int id) => _data.GetClubById(id);
        public List<ClubDto> SearchClubs(string keyword) => _data.SearchClubs(keyword);
        public int AddClub(ClubDto club) => _data.AddClub(club);
        public bool UpdateClub(ClubDto club) => _data.UpdateClub(club);
        public bool DeleteClub(int id) => _data.DeleteClub(id);

        public List<CompetitionDto> GetAllCompetitions() => _data.GetAllCompetitions();
        public CompetitionDto? GetCompetitionById(int id) => _data.GetCompetitionById(id);
        public List<CompetitionDto> SearchCompetitions(string keyword) => _data.SearchCompetitions(keyword);
        public int AddCompetition(CompetitionDto comp) => _data.AddCompetition(comp);
        public bool UpdateCompetition(CompetitionDto comp) => _data.UpdateCompetition(comp);
        public bool DeleteCompetition(int id) => _data.DeleteCompetition(id);

        public List<ClubCompetitionDto> GetAllEnrollments() => _data.GetAllEnrollments();
        public List<ClubCompetitionDto> GetEnrollmentsByClub(int clubId) => _data.GetEnrollmentsByClub(clubId);
        public List<ClubCompetitionDto> GetEnrollmentsByCompetition(int competitionId) => _data.GetEnrollmentsByCompetition(competitionId);
        public bool EnrollClub(int clubId, int competitionId) => _data.EnrollClub(clubId, competitionId);
        public bool UnenrollClub(int clubId, int competitionId) => _data.UnenrollClub(clubId, competitionId);

        public List<RegionDto> GetAllRegions() => _data.GetAllRegions();
        public RegionDto? GetRegionById(int id) => _data.GetRegionById(id);

        public List<AppConfigDto> GetAllConfigs() => _data.GetAllConfigs();
        public AppConfigDto? GetConfigById(int id) => _data.GetConfigById(id);
        public AppConfigDto? GetConfigByKey(string key) => _data.GetConfigByKey(key);
    }
}
