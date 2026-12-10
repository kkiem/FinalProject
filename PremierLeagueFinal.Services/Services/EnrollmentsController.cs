using Microsoft.AspNetCore.Mvc;
using PremierLeagueFinal.Services.Business;
using PremierLeagueFinal.Services.Models;

namespace PremierLeagueFinal.Services.Services
{
    [ApiController]
    [Route("api/enrollments")]
    public class EnrollmentsController : ControllerBase
    {
        private readonly PremierLeagueBusiness _business;
        public EnrollmentsController(PremierLeagueBusiness business) => _business = business;

        [HttpGet]
        public ActionResult<List<EnrollmentServiceModel>> GetAll() => Ok(_business.GetAllEnrollments().Select(ToModel).ToList());

        [HttpGet("club/{clubId}")]
        public ActionResult<List<EnrollmentServiceModel>> GetByClub(int clubId) => Ok(_business.GetEnrollmentsByClub(clubId).Select(ToModel).ToList());

        [HttpGet("competition/{competitionId}")]
        public ActionResult<List<EnrollmentServiceModel>> GetByCompetition(int competitionId) => Ok(_business.GetEnrollmentsByCompetition(competitionId).Select(ToModel).ToList());

        [HttpPost]
        public IActionResult Enroll([FromBody] EnrollmentRequest req) =>
            _business.EnrollClub(req.ClubID, req.CompetitionID)
                ? Ok(new { message = "Club enrolled successfully." })
                : Conflict(new { message = "Club is already enrolled in this competition." });

        [HttpDelete]
        public IActionResult Unenroll([FromQuery] int clubId, [FromQuery] int competitionId) =>
            _business.UnenrollClub(clubId, competitionId) ? NoContent() : NotFound();

        private static EnrollmentServiceModel ToModel(ClubCompetitionDto d) => new()
        { ClubID = d.ClubID, ClubName = d.ClubName, CompetitionID = d.CompetitionID, CompetitionName = d.CompetitionName, Season = d.Season };
    }
}
