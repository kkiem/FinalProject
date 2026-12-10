namespace PremierLeagueFinal.Client.MVC.Models
{
    public class ClubModel
    {
        public int ClubID { get; set; }
        public string ClubName { get; set; } = string.Empty;
        public string City { get; set; } = string.Empty;
        public string Stadium { get; set; } = string.Empty;
        public int? RegionID { get; set; }
        public string? RegionName { get; set; }
    }

    public class CompetitionModel
    {
        public int CompetitionID { get; set; }
        public string CompetitionName { get; set; } = string.Empty;
        public string Season { get; set; } = string.Empty;
        public string Tier { get; set; } = string.Empty;
    }

    public class EnrollmentModel
    {
        public int ClubID { get; set; }
        public string ClubName { get; set; } = string.Empty;
        public int CompetitionID { get; set; }
        public string CompetitionName { get; set; } = string.Empty;
        public string Season { get; set; } = string.Empty;
    }

    public class EnrollmentRequest
    {
        public int ClubID { get; set; }
        public int CompetitionID { get; set; }
    }

    public class RegionModel
    {
        public int RegionID { get; set; }
        public string RegionName { get; set; } = string.Empty;
    }

    public class AppConfigModel
    {
        public int ConfigID { get; set; }
        public string ConfigKey { get; set; } = string.Empty;
        public string ConfigValue { get; set; } = string.Empty;
        public string? Description { get; set; }
    }

    public class UiSettings
    {
        public bool DarkMode { get; set; } = false;
        public bool AskBeforeDelete { get; set; } = true;
        public string AppTitle { get; set; } = "Premier League Manager";
    }

    public class DashboardViewModel
    {
        public int ClubCount { get; set; }
        public int CompetitionCount { get; set; }
        public int EnrollmentCount { get; set; }
        public int RegionCount { get; set; }
        public List<AppConfigModel> Configs { get; set; } = new();
    }

    public class ClubsPageViewModel
    {
        public List<ClubModel> Clubs { get; set; } = new();
        public List<RegionModel> Regions { get; set; } = new();
        public string? Search { get; set; }
        public ClubModel EditClub { get; set; } = new();
        public bool IsEditing => EditClub.ClubID > 0;
    }

    public class CompetitionsPageViewModel
    {
        public List<CompetitionModel> Competitions { get; set; } = new();
        public string? Search { get; set; }
        public CompetitionModel EditCompetition { get; set; } = new();
        public bool IsEditing => EditCompetition.CompetitionID > 0;
    }

    public class EnrollmentsPageViewModel
    {
        public List<EnrollmentModel> Enrollments { get; set; } = new();
        public List<ClubModel> Clubs { get; set; } = new();
        public List<CompetitionModel> Competitions { get; set; } = new();
        public int? FilterClubId { get; set; }
        public int? FilterCompId { get; set; }
    }

    public class LookupConfigViewModel
    {
        public List<RegionModel> Regions { get; set; } = new();
        public List<AppConfigModel> Configs { get; set; } = new();
    }
}
