using Microsoft.AspNetCore.Mvc;
using StatusCodeTeacher.Models;
using StatusCodeTeacher.Services;

namespace StatusCodeTeacher.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class StatusCodeController : ControllerBase
    {
        private readonly StatusCodeAIService _aiService;

        public StatusCodeController(StatusCodeAIService aiService)
        {
            _aiService = aiService;
        }

        [HttpGet("{code}")]
        public async Task<ActionResult<StatusCodeInfo>> GetStatusCode(int code)
        {
            try
            {
                var result = await _aiService.GetStatusCodeExplanation(code);
                return Ok(result);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = ex.Message });
            }
        }
    }
}