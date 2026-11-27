using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;

namespace StudentManagement.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class MonitoringController : ControllerBase
    {
        private readonly ILogger<MonitoringController> _logger;

        public MonitoringController(ILogger<MonitoringController> logger)
        {
            _logger = logger;
        }

        // 1. Normal API
        [HttpGet("Normal")]
        public IActionResult Normal()
        {
            _logger.LogInformation("Normal API called");

            return Ok(new
            {
                message = "API is working",
                dateTime = DateTime.UtcNow
            });
        }


        // 2. Slow API - 5 seconds
        [HttpGet("Slow")]
        public async Task<IActionResult> Slow()
        {
            _logger.LogInformation("Slow API started");

            await Task.Delay(5000);

            _logger.LogInformation("Slow API completed");

            return Ok(new
            {
                message = "Slow API completed",
                responseTime = "5 seconds"
            });
        }


        // 3. Bad Request - HTTP 400
        [HttpGet("BadRequest")]
        public IActionResult BadRequestTest()
        {
            _logger.LogWarning("Bad request test API called");

            return BadRequest(new
            {
                message = "This is a test 400 error"
            });
        }


        // 4. Internal Server Error - HTTP 500
        [HttpGet("ServerError")]
        public IActionResult ServerError()
        {
            _logger.LogError("Testing HTTP 500 error");

            return StatusCode(500, new
            {
                message = "This is a test 500 error"
            });
        }


        // 5. Exception
        [HttpGet("Exception")]
        public IActionResult ExceptionTest()
        {
            try
            {
                int a = 10;
                int b = 0;

                int result = a / b;

                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Test exception occurred");

                throw;
            }
        }


        // 6. Custom log
        [HttpGet("Logs")]
        public IActionResult Logs()
        {
            _logger.LogInformation("Information log generated");

            _logger.LogWarning("Warning log generated");

            return Ok(new
            {
                message = "Logs generated successfully"
            });
        }


        // 7. Variable delay
        [HttpGet("Delay/{seconds}")]
        public async Task<IActionResult> Delay(int seconds)
        {
            if (seconds < 1 || seconds > 30)
            {
                return BadRequest("Seconds must be between 1 and 30");
            }

            _logger.LogInformation(
                "Delay API started with {Seconds} seconds",
                seconds);

            var stopwatch = Stopwatch.StartNew();

            await Task.Delay(seconds * 1000);

            stopwatch.Stop();

            return Ok(new
            {
                message = "Delay completed",
                requestedSeconds = seconds,
                actualMilliseconds = stopwatch.ElapsedMilliseconds
            });
        }
    }
}
