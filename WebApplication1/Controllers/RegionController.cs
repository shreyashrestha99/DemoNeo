using Microsoft.AspNetCore.Mvc;
using BackendNeoDemo.Services;
using BackendNeoDemo.Models;

namespace WebApplication1.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class RegionController : ControllerBase
    {
        private readonly RegionService _regionService;

        public RegionController(RegionService regionService)
        {
            _regionService = regionService;
        }

        // GET: api/region
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var regions = await _regionService.GetAllRegions();
            return Ok(regions);
        }

        // GET: api/region/1
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var region = await _regionService.GetRegionById(id);
            if (region == null)
                return NotFound($"Region with ID {id} not found");
            return Ok(region);
        }

        // POST: api/region
        [HttpPost]
        public async Task<IActionResult> Add([FromBody] Region region)
        {
            if (string.IsNullOrWhiteSpace(region.RegionName))
                return BadRequest("Region name cannot be empty");
            await _regionService.AddRegionSync(region);
            return Ok("Region added successfully");
        }

        // PUT: api/region
        [HttpPut]
        public async Task<IActionResult> Update([FromBody] Region region)
        {
            if (region.RegionId <= 0)
                return BadRequest("Invalid region ID");
            if (string.IsNullOrWhiteSpace(region.RegionName))
                return BadRequest("Region name cannot be empty");
            await _regionService.UpdateRegion(region);
            return Ok("Region updated successfully");
        }

        // DELETE: api/region/1
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            if (id <= 0)
                return BadRequest("Invalid region ID");
            await _regionService.DeleteRegion(id);
            return Ok("Region deleted successfully");
        }
    }
}