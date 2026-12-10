using Microsoft.AspNetCore.Mvc;
using PremierLeagueFinal.Services.Business;
using PremierLeagueFinal.Services.Models;

namespace PremierLeagueFinal.Services.Services
{
    [ApiController]
    [Route("api/clubs")]
    public class ClubsController : ControllerBase
    {
        private readonly PremierLeagueBusiness _business;
        public ClubsController(PremierLeagueBusiness business) => _business = business;

        [HttpGet]
        public ActionResult<List<ClubServiceModel>> GetAll() => Ok(_business.GetAllClubs().Select(ToModel).ToList());

        [HttpGet("{id}")]
        public ActionResult<ClubServiceModel> GetById(int id)
        {
            var dto = _business.GetClubById(id);
            return dto == null ? NotFound() : Ok(ToModel(dto));
        }

        [HttpGet("search")]
        public ActionResult<List<ClubServiceModel>> Search([FromQuery] string keyword = "") =>
            Ok(_business.SearchClubs(keyword).Select(ToModel).ToList());

        [HttpPost]
        public ActionResult<ClubServiceModel> Create([FromBody] ClubServiceModel model)
        {
            var id = _business.AddClub(ToDto(model));
            var created = _business.GetClubById(id);
            return CreatedAtAction(nameof(GetById), new { id }, created != null ? ToModel(created) : model);
        }

        [HttpPut("{id}")]
        public IActionResult Update(int id, [FromBody] ClubServiceModel model)
        {
            var dto = ToDto(model);
            dto.ClubID = id;
            return _business.UpdateClub(dto) ? NoContent() : NotFound();
        }

        [HttpDelete("{id}")]
        public IActionResult Delete(int id) => _business.DeleteClub(id) ? NoContent() : NotFound();

        private static ClubServiceModel ToModel(ClubDto d) => new()
        { ClubID = d.ClubID, ClubName = d.ClubName, City = d.City, Stadium = d.Stadium, RegionID = d.RegionID, RegionName = d.RegionName };

        private static ClubDto ToDto(ClubServiceModel m) => new()
        { ClubID = m.ClubID, ClubName = m.ClubName, City = m.City, Stadium = m.Stadium, RegionID = m.RegionID };
    }
}
