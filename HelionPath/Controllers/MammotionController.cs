using Microsoft.AspNetCore.Mvc;
using HelionPath.Services.Mammotion;
using HelionPath.Services.Mammotion.MammotionModels;

namespace HelionPath.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class MammotionController : ControllerBase
    {
        private readonly IMammotionClient _client;

        public MammotionController(IMammotionClient client)
        {
            _client = client;
        }

        [HttpGet("mowers")]
        public async Task<IActionResult> GetMowers()
        {
            var res = await _client.GetMowersAsync();
            if (res == null) return StatusCode(502);
            return Ok(res);
        }

        [HttpGet("mowers/{deviceId}")]
        public async Task<IActionResult> GetMower(string deviceId)
        {
            var res = await _client.GetMowerAsync(deviceId);
            if (res == null) return StatusCode(502);
            return Ok(res);
        }

        [HttpGet("mower/{deviceId}/plan")]
        public async Task<IActionResult> GetMowerPlan(string deviceId)
        {
            var res = await _client.GetMowerPlanAsync(deviceId);
            if (res == null) return StatusCode(502);
            return Ok(res);
        }

        [HttpPost("mower/action")]
        public async Task<IActionResult> SendMowerAction([FromBody] WorkActionRequest request)
        {
            var res = await _client.SendMowerActionAsync(request);
            if (res == null) return StatusCode(502);
            return Ok(res);
        }
    }
}
