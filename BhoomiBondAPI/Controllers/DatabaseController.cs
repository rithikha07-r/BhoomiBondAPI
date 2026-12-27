
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;

namespace BhoomiBondAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DatabaseController : ControllerBase
    {
        private readonly IConfiguration _configuration;

        public DatabaseController(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        [HttpGet("test")]
        public IActionResult TestConnection()
        {
            try
            {
                string connectionString = _configuration
                    .GetConnectionString("DefaultConnection")!;

                using SqlConnection connection =
                    new SqlConnection(connectionString);

                connection.Open();

                return Ok(new
                {
                    success = true,
                    message = "BhoomiBond database connected successfully!"
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    success = false,
                    message = "Database connection failed.",
                    error = ex.Message
                });
            }
        }
    }
}
