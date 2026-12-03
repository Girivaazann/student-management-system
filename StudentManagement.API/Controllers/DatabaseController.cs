using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using StudentManagement.API.Data;

namespace StudentManagement.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class DatabaseController : ControllerBase
    {
        private readonly DbConnectionFactory _factory;
        private readonly ILogger<DatabaseController> _logger;

        public DatabaseController(
            DbConnectionFactory factory,
            ILogger<DatabaseController> logger)
        {
            _factory = factory;
            _logger = logger;
        }

        [HttpGet("test")]
        public async Task<IActionResult> TestConnection()
        {
            try
            {
                using var connection = _factory.CreateConnection();

                await connection.OpenAsync();

                return Ok(new
                {
                    success = true,
                    message = "Database connected successfully",
                    database = connection.Database
                });
            }
            catch (SqlException ex)
            {
                _logger.LogError(ex, "Database connection failed");

                return StatusCode(500, new
                {
                    success = false,
                    message = "Database connection failed"
                });
            }
        }
    }
}