using Healthcare.Infrastructure.Data;
using Microsoft.AspNetCore.Mvc;

namespace HealthcareAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class DatabaseTestController : ControllerBase
    {
        private readonly IConfiguration _configuration;

        public DatabaseTestController(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        [HttpGet("test-connection")]
        public ActionResult<string> TestConnection()
        {
            var connectionString = _configuration.GetConnectionString("DefaultConnection");
            var result = DatabaseTest.TestConnection(connectionString);
            
            if (result)
            {
                return Ok("Database connection successful!");
            }
            else
            {
                return BadRequest("Failed to connect to database.");
            }
        }
    }
}