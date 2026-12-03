using Microsoft.Extensions.Configuration;
using StudentManagement.API.Data;
using System.Data;
using Xunit;

namespace StudentManagement.Tests
{
    public class DatabaseIntegrationTests
    {
        private readonly DbConnectionFactory _factory;

        public DatabaseIntegrationTests()
        {
            var configuration = new ConfigurationBuilder()
                .SetBasePath(AppContext.BaseDirectory)
                .AddJsonFile("appsettings.json")
                .Build();

            _factory = new DbConnectionFactory(configuration);
        }

        [Fact]
        public async Task DatabaseConnection_ShouldOpenSuccessfully()
        {
            using var connection = _factory.CreateConnection();

            await connection.OpenAsync();

            Assert.Equal(ConnectionState.Open, connection.State);
        }

        [Fact]
        public async Task Database_ShouldHaveCorrectName()
        {
            using var connection = _factory.CreateConnection();

            await connection.OpenAsync();

            Assert.Equal(
                "StudentManagementDB_ADONET",
                connection.Database);
        }

        [Fact]
        public async Task StudentsTable_ShouldExist()
        {
            using var connection = _factory.CreateConnection();

            await connection.OpenAsync();

            using var command = connection.CreateCommand();

            command.CommandText = @"
                SELECT COUNT(*)
                FROM INFORMATION_SCHEMA.TABLES
                WHERE TABLE_SCHEMA = 'dbo'
                AND TABLE_NAME = 'Students'";

            var result = await command.ExecuteScalarAsync();

            Assert.Equal(1, Convert.ToInt32(result));
        }
    }
}