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
using Z.Dapper.Plus;
using Microsoft.IdentityModel.Logging;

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
        public async Task BulkInsertAsync(Employee[] employees)
        {
            using var connection = new NpgsqlConnection(_connectionString);

            await connection.BulkInsertAsync(employees);
        }
        public async Task<List<Employee>> GetMaleWithFLastNameAsync()
        {
            using var connection = new NpgsqlConnection(_connectionString);

            var sql = @"SELECT Id, FullName, BirthDate, Gender 
                    FROM Employees 
                    WHERE Gender = 'Male' AND FullName LIKE 'F%'";

            var result = await connection.QueryAsync<Employee>(sql);
            return result.ToList();
        }
        public async Task<List<Employee>> OptimizedGetMaleWithFLastNameAsync()
        {
            using var connection = new NpgsqlConnection(_connectionString);

            var sql = @"SELECT Id, FullName, BirthDate, Gender 
                    FROM Employees 
                    WHERE Gender = 'Male' AND FullName LIKE 'F%'";

            var result = await connection.QueryAsync<Employee>(sql);
            return result.AsList();
        }

        public async Task CreateIndexAsync()
        {
            using var connection = new NpgsqlConnection(_connectionString);
            connection.Open();

            var sql = @"
                CREATE INDEX IF NOT EXISTS idx_employees_gender_name 
                ON Employees (Gender, FullName) 
                WHERE Gender = 'Male' AND FullName LIKE 'F%'";

            await connection.ExecuteAsync(sql);
        }
        public async Task DeleteIndexAsync()
        {
            using var connection = new NpgsqlConnection(_connectionString);
            connection.Open();

            var sql = @"
                DROP INDEX IF EXISTS idx_employees_gender_name";

            await connection.ExecuteAsync(sql);
        }
    }
}
