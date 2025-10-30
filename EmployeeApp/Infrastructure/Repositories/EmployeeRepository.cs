using EmployeeApp.Domain.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Dapper;
using Npgsql;
using EmployeeApp.Shared.Config;
using EmployeeApp.Domain.Entities;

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
            connection.Open();

            var sql = @"
                CREATE TABLE IF NOT EXISTS Employees (
                    Id UUID PRIMARY KEY,
                    FullName VARCHAR(255) NOT NULL,
                    BirthDate DATE NOT NULL,
                    Gender VARCHAR(10) NOT NULL
                )";

            await connection.ExecuteAsync(sql);
        }
        public async Task<int> InsertAsync(Employee employee)
        {
            using var connection = new NpgsqlConnection(_connectionString);
            connection.Open();

            var sql = @"INSERT INTO Employees (Id, FullName, BirthDate, Gender) 
                    VALUES (@Id, @FullName, @BirthDate, @Gender)";

            return await connection.ExecuteAsync(sql, employee);
        }
        public async Task<List<Employee>> GetAllAsync()
        {
            using var connection = new NpgsqlConnection(_connectionString);

            var sql = @"SELECT DISTINCT ON (FullName, BirthDate) 
                    Id, FullName, BirthDate, Gender 
                    FROM Employees 
                    ORDER BY FullName, BirthDate";

            var result = await connection.QueryAsync<Employee>(sql);
            return result.ToList();
        }
        public async Task<int> BulkInsertAsync(Employee[] employees)
        {
            using var connection = new NpgsqlConnection(_connectionString);

            var sql = @"INSERT INTO Employees (Id, FullName, BirthDate, Gender) 
                VALUES (@Id, @FullName, @BirthDate, @Gender)";

            return await connection.ExecuteAsync(sql, employees);
        }
    }
}
