using Exercise_1;
using Microsoft.AspNetCore.Mvc;
using Pena_Activity;

namespace Pena_Activity.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class WeatherForecastController : ControllerBase
    {
        private static readonly string[] Summaries = new[]
        {
            "Freezing", "Bracing", "Chilly", "Cool", "Mild", "Warm",
            "Balmy", "Hot", "Sweltering", "Scorching"
        };

        private readonly ILogger<WeatherForecastController> _logger;

        public WeatherForecastController(ILogger<WeatherForecastController> logger)
        {
            _logger = logger;
        }

        [HttpGet(Name = "GetWeatherForecast")]
        public IActionResult Get()
        {
            var forecasts = Enumerable.Range(1, 5).Select(index => new WeatherForecast
            {
                Date = DateOnly.FromDateTime(DateTime.Now.AddDays(index)),
                TemperatureC = Random.Shared.Next(-20, 55),
                Summary = Summaries[Random.Shared.Next(Summaries.Length)]
            }).ToArray();

            return Ok(forecasts);
        }

        [HttpGet("hello")]
        public IActionResult GetHello([FromQuery] string? name, [FromQuery] string? age)
        {
            return Ok(new { message = $"Hello {name ?? "Guest"} - {age ?? "Unknown"}" });
        }

        [HttpPost("hello")]
        public IActionResult PostHello([FromBody] HelloPostDto? dto)
        {
            return Ok(new { greeting = dto?.Greeting ?? "No greeting provided" });
        }

        [HttpPut("hello")]
        public IActionResult PutHello([FromBody] HelloPutDto? dto)
        {
            return Ok(new
            {
                status = string.IsNullOrWhiteSpace(dto?.Name) ? "not updated" : "updated",
                name = dto?.Name ?? "No name provided"
            });
        }

        [HttpDelete("hello")]
        public IActionResult DeleteHello([FromQuery] string? query)
        {
            return Ok(new { deleted = string.IsNullOrWhiteSpace(query) ? "No query provided" : query });
        }
    }

    public class HelloPostDto
    {
        public string? Greeting { get; set; }
    }

    public class HelloPutDto
    {
        public string? Name { get; set; }
    }
}
