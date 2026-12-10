using Microsoft.AspNetCore.Mvc;
using PremierLeagueFinal.Services.Business;
using PremierLeagueFinal.Services.Models;

namespace PremierLeagueFinal.Services.Services
{
    [ApiController]
    [Route("api/competitions")]
    public class CompetitionsController : ControllerBase
    {
        private readonly PremierLeagueBusiness _business;
        public CompetitionsController(PremierLeagueBusiness business) => _business = business;

        [HttpGet]
        public ActionResult<List<CompetitionServiceModel>> GetAll() => Ok(_business.GetAllCompetitions().Select(ToModel).ToList());

        [HttpGet("{id}")]
        public ActionResult<CompetitionServiceModel> GetById(int id)
        {
            var dto = _business.GetCompetitionById(id);
            return dto == null ? NotFound() : Ok(ToModel(dto));
        }

        [HttpGet("search")]
        public ActionResult<List<CompetitionServiceModel>> Search([FromQuery] string keyword = "") =>
            Ok(_business.SearchCompetitions(keyword).Select(ToModel).ToList());

        [HttpPost]
        public ActionResult<CompetitionServiceModel> Create([FromBody] CompetitionServiceModel model)
        {
            var id = _business.AddCompetition(ToDto(model));
            var created = _business.GetCompetitionById(id);
            return CreatedAtAction(nameof(GetById), new { id }, created != null ? ToModel(created) : model);
        }

        [HttpPut("{id}")]
        public IActionResult Update(int id, [FromBody] CompetitionServiceModel model)
        {
            var dto = ToDto(model);
            dto.CompetitionID = id;
            return _business.UpdateCompetition(dto) ? NoContent() : NotFound();
        }

        [HttpDelete("{id}")]
        public IActionResult Delete(int id) => _business.DeleteCompetition(id) ? NoContent() : NotFound();

        private static CompetitionServiceModel ToModel(CompetitionDto d) => new()
        { CompetitionID = d.CompetitionID, CompetitionName = d.CompetitionName, Season = d.Season, Tier = d.Tier };

        private static CompetitionDto ToDto(CompetitionServiceModel m) => new()
        { CompetitionID = m.CompetitionID, CompetitionName = m.CompetitionName, Season = m.Season, Tier = m.Tier };
    }
}
