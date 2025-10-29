using EmployeeApp.Domain.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Dapper;
using Npgsql;
using EmployeeApp.Shared.Config;

namespace EmployeeApp.Infrastructure.Repositories
{
    public class EmployeeRepository : IEmployeeRepository
    {
        private readonly string _connectionString;

        public EmployeeRepository(DatabaseConfig config)
        {
            _connectionString = config.ConnectionString;
        }

        public async Task CreateTableAsync()
        {
            using var connection = new NpgsqlConnection(_connectionString);

            var sql = @"
                CREATE TABLE IF NOT EXISTS Employees (
                    Id UUID PRIMARY KEY,
                    FullName VARCHAR(255) NOT NULL,
                    BirthDate DATE NOT NULL,
                    Gender VARCHAR(10) NOT NULL,
                    CreatedAt TIMESTAMP DEFAULT CURRENT_TIMESTAMP
                )";

            await connection.ExecuteAsync(sql);
        }
    }
}
