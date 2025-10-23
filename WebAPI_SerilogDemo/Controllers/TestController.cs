using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace WebAPI_SerilogDemo.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TestController : ControllerBase
    {
        private readonly ILogger<TestController> _logger;

        public TestController(ILogger<TestController> logger)
        {
            _logger = logger;
        }

        [HttpGet("check")]
        public IActionResult CheckLogging()
        {
            _logger.LogInformation("CheckLogging endpoint hit at {time}", DateTime.Now);

            try
            {
                int a = 10;
                int b = 0;
                int c = a / b; // Generates DivideByZeroException
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "An exception occurred while dividing numbers.");
                return StatusCode(500, "Internal Server Error");
            }

            return Ok("Logging test successful!");
        }
    }
}
