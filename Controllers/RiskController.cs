using BackendEjercicio2.Services;
using Microsoft.AspNetCore.Mvc;

namespace BackendEjercicio2.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class RiskController : ControllerBase
    {
        private readonly IRiskService _riskService;

        public RiskController(IRiskService riskService)
        {
            _riskService = riskService;
        }

        // POST: api/risk/{providerId}/all
        [HttpPost("{providerId}/all")]
        public async Task<IActionResult> RunAllSourcesRisk(int providerId)
        {
            try
            {
                var result = await _riskService.RunRiskAsync(providerId);
                return Ok(result);
            }
            catch (Exception ex)
            {
                return BadRequest(new { error = ex.Message });
            }
        }

        // POST: api/risk/{providerId}/source/{sourceName}
        [HttpPost("{providerId}/source/{sourceName}")]
        public async Task<IActionResult> RunSourceRisk(int providerId, string sourceName)
        {
            try
            {
                var result = await _riskService.RunRiskBySourceAsync(providerId, sourceName);
                return Ok(result);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { error = ex.Message });
            }
            catch (Exception ex)
            {
                return BadRequest(new { error = ex.Message });
            }
        }
    }
}