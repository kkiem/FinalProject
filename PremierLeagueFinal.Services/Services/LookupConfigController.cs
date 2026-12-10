using Microsoft.AspNetCore.Mvc;
using PremierLeagueFinal.Services.Business;
using PremierLeagueFinal.Services.Models;

namespace PremierLeagueFinal.Services.Services
{
    [ApiController]
    [Route("api")]
    public class LookupConfigController : ControllerBase
    {
        private readonly PremierLeagueBusiness _business;
        public LookupConfigController(PremierLeagueBusiness business) => _business = business;

        [HttpGet("regions")]
        public ActionResult<List<RegionServiceModel>> GetAllRegions() =>
            Ok(_business.GetAllRegions().Select(r => new RegionServiceModel { RegionID = r.RegionID, RegionName = r.RegionName }).ToList());

        [HttpGet("regions/{id}")]
        public ActionResult<RegionServiceModel> GetRegionById(int id)
        {
            var r = _business.GetRegionById(id);
            return r == null ? NotFound() : Ok(new RegionServiceModel { RegionID = r.RegionID, RegionName = r.RegionName });
        }

        [HttpGet("configs")]
        public ActionResult<List<AppConfigServiceModel>> GetAllConfigs() =>
            Ok(_business.GetAllConfigs().Select(c => new AppConfigServiceModel { ConfigID = c.ConfigID, ConfigKey = c.ConfigKey, ConfigValue = c.ConfigValue, Description = c.Description }).ToList());

        [HttpGet("configs/{id:int}")]
        public ActionResult<AppConfigServiceModel> GetConfigById(int id)
        {
            var c = _business.GetConfigById(id);
            return c == null ? NotFound() : Ok(new AppConfigServiceModel { ConfigID = c.ConfigID, ConfigKey = c.ConfigKey, ConfigValue = c.ConfigValue, Description = c.Description });
        }

        [HttpGet("configs/key/{key}")]
        public ActionResult<AppConfigServiceModel> GetConfigByKey(string key)
        {
            var c = _business.GetConfigByKey(key);
            return c == null ? NotFound() : Ok(new AppConfigServiceModel { ConfigID = c.ConfigID, ConfigKey = c.ConfigKey, ConfigValue = c.ConfigValue, Description = c.Description });
        }
    }
}
