using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Moq;
using Xunit;
using StudentManagement.API.Controllers;
using StudentManagement.API.Data;

namespace StudentManagement.Tests
{
    public class DatabaseControllerTests
    {
        private readonly Mock<ILogger<DatabaseController>> _logger;

        public DatabaseControllerTests()
        {
            _logger = new Mock<ILogger<DatabaseController>>();
        }

        // TEST 1: Successful database connection
        [Fact]
        public async Task TestConnection_ValidDatabase_ShouldReturnOk()
        {
            var configuration = new ConfigurationBuilder()
                .SetBasePath(AppContext.BaseDirectory)
                .AddJsonFile("appsettings.json")
                .Build();

            var factory = new DbConnectionFactory(configuration);

            var controller = new DatabaseController(
                factory, _logger.Object);

            var result = await controller.TestConnection();

            var okResult = Assert.IsType<OkObjectResult>(result);

            Assert.Equal(200, okResult.StatusCode);
            Assert.NotNull(okResult.Value);

            var success = okResult.Value.GetType()
                .GetProperty("success")!
                .GetValue(okResult.Value);

            var message = okResult.Value.GetType()
                .GetProperty("message")!
                .GetValue(okResult.Value);

            Assert.Equal(true, success);

            Assert.Equal(
                "Database connected successfully",
                message);
        }

        // TEST 2: Failed database connection
        [Fact]
        public async Task TestConnection_InvalidDatabase_ShouldReturn500()
        {
            var settings = new Dictionary<string, string?>
            {
                {
                    "ConnectionStrings:DefaultConnection",
                    "Server=tcp:127.0.0.1,1;" +
                    "Database=InvalidDatabase;" +
                    "Integrated Security=True;" +
                    "TrustServerCertificate=True;" +
                    "Connect Timeout=1;" +
                    "ConnectRetryCount=0;"
                }
            };

            var configuration = new ConfigurationBuilder()
                .AddInMemoryCollection(settings)
                .Build();

            var factory = new DbConnectionFactory(configuration);

            var controller = new DatabaseController(
                factory, _logger.Object);

            var result = await controller.TestConnection();

            var errorResult = Assert.IsType<ObjectResult>(result);

            Assert.Equal(500, errorResult.StatusCode);
            Assert.NotNull(errorResult.Value);

            var success = errorResult.Value.GetType()
                .GetProperty("success")!
                .GetValue(errorResult.Value);

            var message = errorResult.Value.GetType()
                .GetProperty("message")!
                .GetValue(errorResult.Value);

            Assert.Equal(false, success);

            Assert.Equal(
                "Database connection failed",
                message);
        }

        // TEST 3: Missing database connection string
        [Fact]
        public void DbConnectionFactory_MissingConnectionString_ShouldThrow()
        {
            var configuration = new ConfigurationBuilder()
                .Build();

            var exception = Assert.Throws<InvalidOperationException>(
                () => new DbConnectionFactory(configuration));

            Assert.Equal(
                "Database connection string not found.",
                exception.Message);
        }
    }
}