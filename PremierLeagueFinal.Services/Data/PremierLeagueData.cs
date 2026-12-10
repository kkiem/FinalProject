using Microsoft.Data.SqlClient;
using PremierLeagueFinal.Services.Models;

namespace PremierLeagueFinal.Services.Data
{
    // DATA LAYER: Handles all direct SQL Server operations via ADO.NET
    public class PremierLeagueData
    {
        private readonly string _connectionString =
            "Server=localhost;Database=PremierLeagueFinalDB;Trusted_Connection=True;TrustServerCertificate=True;";

        public List<ClubDto> GetAllClubs()
        {
            var list = new List<ClubDto>();
            using var conn = new SqlConnection(_connectionString);
            string sql = @"SELECT c.ClubID, c.ClubName, c.City, c.Stadium, c.RegionID, r.RegionName
                           FROM Club c LEFT JOIN Region r ON c.RegionID = r.RegionID ORDER BY c.ClubID";
            using var cmd = new SqlCommand(sql, conn);
            conn.Open();
            using var reader = cmd.ExecuteReader();
            while (reader.Read()) list.Add(MapClub(reader));
            return list;
        }

        public ClubDto? GetClubById(int id)
        {
            using var conn = new SqlConnection(_connectionString);
            string sql = @"SELECT c.ClubID, c.ClubName, c.City, c.Stadium, c.RegionID, r.RegionName
                           FROM Club c LEFT JOIN Region r ON c.RegionID = r.RegionID WHERE c.ClubID = @id";
            using var cmd = new SqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@id", id);
            conn.Open();
            using var reader = cmd.ExecuteReader();
            return reader.Read() ? MapClub(reader) : null;
        }

        public List<ClubDto> SearchClubs(string keyword)
        {
            var list = new List<ClubDto>();
            using var conn = new SqlConnection(_connectionString);
            string sql = @"SELECT c.ClubID, c.ClubName, c.City, c.Stadium, c.RegionID, r.RegionName
                           FROM Club c LEFT JOIN Region r ON c.RegionID = r.RegionID
                           WHERE c.ClubName LIKE @kw OR c.City LIKE @kw OR c.Stadium LIKE @kw ORDER BY c.ClubID";
            using var cmd = new SqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@kw", $"%{keyword}%");
            conn.Open();
            using var reader = cmd.ExecuteReader();
            while (reader.Read()) list.Add(MapClub(reader));
            return list;
        }

        public int AddClub(ClubDto club)
        {
            using var conn = new SqlConnection(_connectionString);
            string sql = @"INSERT INTO Club (ClubName, City, Stadium, RegionID)
                           VALUES (@name, @city, @stadium, @regionId); SELECT SCOPE_IDENTITY();";
            using var cmd = new SqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@name", club.ClubName);
            cmd.Parameters.AddWithValue("@city", club.City);
            cmd.Parameters.AddWithValue("@stadium", club.Stadium);
            cmd.Parameters.AddWithValue("@regionId", (object?)club.RegionID ?? DBNull.Value);
            conn.Open();
            return Convert.ToInt32(cmd.ExecuteScalar());
        }

        public bool UpdateClub(ClubDto club)
        {
            using var conn = new SqlConnection(_connectionString);
            string sql = @"UPDATE Club SET ClubName = @name, City = @city, Stadium = @stadium, RegionID = @regionId
                           WHERE ClubID = @id";
            using var cmd = new SqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@id", club.ClubID);
            cmd.Parameters.AddWithValue("@name", club.ClubName);
            cmd.Parameters.AddWithValue("@city", club.City);
            cmd.Parameters.AddWithValue("@stadium", club.Stadium);
            cmd.Parameters.AddWithValue("@regionId", (object?)club.RegionID ?? DBNull.Value);
            conn.Open();
            return cmd.ExecuteNonQuery() > 0;
        }

        public bool DeleteClub(int id)
        {
            using var conn = new SqlConnection(_connectionString);
            using var cmd = new SqlCommand("DELETE FROM Club WHERE ClubID = @id", conn);
            cmd.Parameters.AddWithValue("@id", id);
            conn.Open();
            return cmd.ExecuteNonQuery() > 0;
        }

        private static ClubDto MapClub(SqlDataReader r) => new ClubDto
        {
            ClubID = r.GetInt32(0), ClubName = r.GetString(1), City = r.GetString(2),
            Stadium = r.GetString(3), RegionID = r.IsDBNull(4) ? null : r.GetInt32(4),
            RegionName = r.IsDBNull(5) ? null : r.GetString(5)
        };

        public List<CompetitionDto> GetAllCompetitions()
        {
            var list = new List<CompetitionDto>();
            using var conn = new SqlConnection(_connectionString);
            using var cmd = new SqlCommand("SELECT CompetitionID, CompetitionName, Season, Tier FROM Competition ORDER BY CompetitionID", conn);
            conn.Open();
            using var reader = cmd.ExecuteReader();
            while (reader.Read()) list.Add(MapCompetition(reader));
            return list;
        }

        public CompetitionDto? GetCompetitionById(int id)
        {
            using var conn = new SqlConnection(_connectionString);
            using var cmd = new SqlCommand("SELECT CompetitionID, CompetitionName, Season, Tier FROM Competition WHERE CompetitionID = @id", conn);
            cmd.Parameters.AddWithValue("@id", id);
            conn.Open();
            using var reader = cmd.ExecuteReader();
            return reader.Read() ? MapCompetition(reader) : null;
        }

        public List<CompetitionDto> SearchCompetitions(string keyword)
        {
            var list = new List<CompetitionDto>();
            using var conn = new SqlConnection(_connectionString);
            string sql = @"SELECT CompetitionID, CompetitionName, Season, Tier FROM Competition
                           WHERE CompetitionName LIKE @kw OR Season LIKE @kw OR Tier LIKE @kw ORDER BY CompetitionID";
            using var cmd = new SqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@kw", $"%{keyword}%");
            conn.Open();
            using var reader = cmd.ExecuteReader();
            while (reader.Read()) list.Add(MapCompetition(reader));
            return list;
        }

        public int AddCompetition(CompetitionDto comp)
        {
            using var conn = new SqlConnection(_connectionString);
            string sql = @"INSERT INTO Competition (CompetitionName, Season, Tier)
                           VALUES (@name, @season, @tier); SELECT SCOPE_IDENTITY();";
            using var cmd = new SqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@name", comp.CompetitionName);
            cmd.Parameters.AddWithValue("@season", comp.Season);
            cmd.Parameters.AddWithValue("@tier", comp.Tier);
            conn.Open();
            return Convert.ToInt32(cmd.ExecuteScalar());
        }

        public bool UpdateCompetition(CompetitionDto comp)
        {
            using var conn = new SqlConnection(_connectionString);
            string sql = "UPDATE Competition SET CompetitionName = @name, Season = @season, Tier = @tier WHERE CompetitionID = @id";
            using var cmd = new SqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@id", comp.CompetitionID);
            cmd.Parameters.AddWithValue("@name", comp.CompetitionName);
            cmd.Parameters.AddWithValue("@season", comp.Season);
            cmd.Parameters.AddWithValue("@tier", comp.Tier);
            conn.Open();
            return cmd.ExecuteNonQuery() > 0;
        }

        public bool DeleteCompetition(int id)
        {
            using var conn = new SqlConnection(_connectionString);
            using var cmd = new SqlCommand("DELETE FROM Competition WHERE CompetitionID = @id", conn);
            cmd.Parameters.AddWithValue("@id", id);
            conn.Open();
            return cmd.ExecuteNonQuery() > 0;
        }

        private static CompetitionDto MapCompetition(SqlDataReader r) => new CompetitionDto
        {
            CompetitionID = r.GetInt32(0), CompetitionName = r.GetString(1),
            Season = r.GetString(2), Tier = r.GetString(3)
        };

        public List<ClubCompetitionDto> GetAllEnrollments()
        {
            var list = new List<ClubCompetitionDto>();
            using var conn = new SqlConnection(_connectionString);
            string sql = @"SELECT cc.ClubID, c.ClubName, cc.CompetitionID, comp.CompetitionName, comp.Season
                           FROM ClubCompetition cc
                           INNER JOIN Club c ON cc.ClubID = c.ClubID
                           INNER JOIN Competition comp ON cc.CompetitionID = comp.CompetitionID
                           ORDER BY c.ClubName, comp.CompetitionName";
            using var cmd = new SqlCommand(sql, conn);
            conn.Open();
            using var reader = cmd.ExecuteReader();
            while (reader.Read()) list.Add(MapEnrollment(reader));
            return list;
        }

        public List<ClubCompetitionDto> GetEnrollmentsByClub(int clubId)
        {
            var list = new List<ClubCompetitionDto>();
            using var conn = new SqlConnection(_connectionString);
            string sql = @"SELECT cc.ClubID, c.ClubName, cc.CompetitionID, comp.CompetitionName, comp.Season
                           FROM ClubCompetition cc
                           INNER JOIN Club c ON cc.ClubID = c.ClubID
                           INNER JOIN Competition comp ON cc.CompetitionID = comp.CompetitionID
                           WHERE cc.ClubID = @clubId ORDER BY comp.CompetitionName";
            using var cmd = new SqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@clubId", clubId);
            conn.Open();
            using var reader = cmd.ExecuteReader();
            while (reader.Read()) list.Add(MapEnrollment(reader));
            return list;
        }

        public List<ClubCompetitionDto> GetEnrollmentsByCompetition(int competitionId)
        {
            var list = new List<ClubCompetitionDto>();
            using var conn = new SqlConnection(_connectionString);
            string sql = @"SELECT cc.ClubID, c.ClubName, cc.CompetitionID, comp.CompetitionName, comp.Season
                           FROM ClubCompetition cc
                           INNER JOIN Club c ON cc.ClubID = c.ClubID
                           INNER JOIN Competition comp ON cc.CompetitionID = comp.CompetitionID
                           WHERE cc.CompetitionID = @compId ORDER BY c.ClubName";
            using var cmd = new SqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@compId", competitionId);
            conn.Open();
            using var reader = cmd.ExecuteReader();
            while (reader.Read()) list.Add(MapEnrollment(reader));
            return list;
        }

        public bool EnrollClub(int clubId, int competitionId)
        {
            using var conn = new SqlConnection(_connectionString);
            conn.Open();
            using (var check = new SqlCommand("SELECT COUNT(*) FROM ClubCompetition WHERE ClubID = @c AND CompetitionID = @comp", conn))
            {
                check.Parameters.AddWithValue("@c", clubId);
                check.Parameters.AddWithValue("@comp", competitionId);
                if (Convert.ToInt32(check.ExecuteScalar()) > 0) return false;
            }
            using var cmd = new SqlCommand("INSERT INTO ClubCompetition (ClubID, CompetitionID) VALUES (@c, @comp)", conn);
            cmd.Parameters.AddWithValue("@c", clubId);
            cmd.Parameters.AddWithValue("@comp", competitionId);
            return cmd.ExecuteNonQuery() > 0;
        }

        public bool UnenrollClub(int clubId, int competitionId)
        {
            using var conn = new SqlConnection(_connectionString);
            using var cmd = new SqlCommand("DELETE FROM ClubCompetition WHERE ClubID = @c AND CompetitionID = @comp", conn);
            cmd.Parameters.AddWithValue("@c", clubId);
            cmd.Parameters.AddWithValue("@comp", competitionId);
            conn.Open();
            return cmd.ExecuteNonQuery() > 0;
        }

        private static ClubCompetitionDto MapEnrollment(SqlDataReader r) => new ClubCompetitionDto
        {
            ClubID = r.GetInt32(0), ClubName = r.GetString(1),
            CompetitionID = r.GetInt32(2), CompetitionName = r.GetString(3), Season = r.GetString(4)
        };

        public List<RegionDto> GetAllRegions()
        {
            var list = new List<RegionDto>();
            using var conn = new SqlConnection(_connectionString);
            using var cmd = new SqlCommand("SELECT RegionID, RegionName FROM Region ORDER BY RegionID", conn);
            conn.Open();
            using var r = cmd.ExecuteReader();
            while (r.Read()) list.Add(new RegionDto { RegionID = r.GetInt32(0), RegionName = r.GetString(1) });
            return list;
        }

        public RegionDto? GetRegionById(int id)
        {
            using var conn = new SqlConnection(_connectionString);
            using var cmd = new SqlCommand("SELECT RegionID, RegionName FROM Region WHERE RegionID = @id", conn);
            cmd.Parameters.AddWithValue("@id", id);
            conn.Open();
            using var r = cmd.ExecuteReader();
            return r.Read() ? new RegionDto { RegionID = r.GetInt32(0), RegionName = r.GetString(1) } : null;
        }

        public List<AppConfigDto> GetAllConfigs()
        {
            var list = new List<AppConfigDto>();
            using var conn = new SqlConnection(_connectionString);
            using var cmd = new SqlCommand("SELECT ConfigID, ConfigKey, ConfigValue, Description FROM AppConfig ORDER BY ConfigID", conn);
            conn.Open();
            using var r = cmd.ExecuteReader();
            while (r.Read()) list.Add(MapConfig(r));
            return list;
        }

        public AppConfigDto? GetConfigById(int id)
        {
            using var conn = new SqlConnection(_connectionString);
            using var cmd = new SqlCommand("SELECT ConfigID, ConfigKey, ConfigValue, Description FROM AppConfig WHERE ConfigID = @id", conn);
            cmd.Parameters.AddWithValue("@id", id);
            conn.Open();
            using var r = cmd.ExecuteReader();
            return r.Read() ? MapConfig(r) : null;
        }

        public AppConfigDto? GetConfigByKey(string key)
        {
            using var conn = new SqlConnection(_connectionString);
            using var cmd = new SqlCommand("SELECT ConfigID, ConfigKey, ConfigValue, Description FROM AppConfig WHERE ConfigKey = @key", conn);
            cmd.Parameters.AddWithValue("@key", key);
            conn.Open();
            using var r = cmd.ExecuteReader();
            return r.Read() ? MapConfig(r) : null;
        }

        private static AppConfigDto MapConfig(SqlDataReader r) => new AppConfigDto
        {
            ConfigID = r.GetInt32(0), ConfigKey = r.GetString(1),
            ConfigValue = r.GetString(2), Description = r.IsDBNull(3) ? null : r.GetString(3)
        };
    }
}
