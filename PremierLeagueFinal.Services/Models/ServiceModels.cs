namespace PremierLeagueFinal.Services.Models
{
    public class ClubServiceModel
    {
        public int ClubID { get; set; }
        public string ClubName { get; set; } = string.Empty;
        public string City { get; set; } = string.Empty;
        public string Stadium { get; set; } = string.Empty;
        public int? RegionID { get; set; }
        public string? RegionName { get; set; }
    }

    public class CompetitionServiceModel
    {
        public int CompetitionID { get; set; }
        public string CompetitionName { get; set; } = string.Empty;
        public string Season { get; set; } = string.Empty;
        public string Tier { get; set; } = string.Empty;
    }

    public class EnrollmentServiceModel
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

    public class RegionServiceModel
    {
        public int RegionID { get; set; }
        public string RegionName { get; set; } = string.Empty;
    }

    public class AppConfigServiceModel
    {
        public int ConfigID { get; set; }
        public string ConfigKey { get; set; } = string.Empty;
        public string ConfigValue { get; set; } = string.Empty;
        public string? Description { get; set; }
    }
}
