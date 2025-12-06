using Microsoft.AspNetCore.Mvc;
using WebApplication6.Models;

namespace WebApplication6.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class WeatherForecastController : ControllerBase
    {
        private static readonly string[] Summaries = new[]
        {
            "Freezing", "Bracing", "Chilly", "Cool", "Mild", "Warm", "Balmy", "Hot", "Sweltering", "Scorching"
        };

        private readonly ILogger<WeatherForecastController> _logger;

        public WeatherForecastController(ILogger<WeatherForecastController> logger)
        {
            _logger = logger;
        }

        [HttpGet(Name = "GetWeatherForecast")]
        public IEnumerable<WeatherForecast> Get()
        {
            return Enumerable.Range(1, 5).Select(index => new WeatherForecast
            {
                Date = DateOnly.FromDateTime(DateTime.Now.AddDays(index)),
                TemperatureC = Random.Shared.Next(-20, 55),
                Summary = Summaries[Random.Shared.Next(Summaries.Length)]
            })
            .ToArray();
        }

        [HttpGet("hello")]
        public IActionResult GetHello()
        {
            return Ok(new { greeting = "hellow" });
        }

 
        [HttpPost("hello")]
        public IActionResult PostHello([FromBody] CreateStudentUpdateRequests dto)
        {
            return Ok(new CreateStudentUpdateResponses
            {
                Data = $"{dto.FirstName} {dto.LastName} - {dto.Course}"
            });
        }

     
        [HttpDelete("hello_Delete")]
        public IActionResult DeleteHello(int id)
        {
            return Ok(new { Data = $"Deleted student with ID {id}" });
        }

   
        [HttpPut("hello_Update")]
        public IActionResult PutHello(int id, [FromBody] CreateStudentUpdateRequests dto)
        {
            return Ok(new CreateStudentUpdateResponses
            {
                Data = $"{dto.FirstName} {dto.LastName} - {dto.Course} (Updated ID: {id})"
            });
        }

      
        public class CreateStudentUpdateResponses
        {
            public string Data { get; set; }
        }

        public class CreateStudentUpdateRequests
        {
            public string FirstName { get; set; }
            public string LastName { get; set; }
            public string Course { get; set; }
        }

    }
}
