using EmployeeApp.Domain.Interfaces;
using EmployeeApp.Domain.Exceptions;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using EmployeeApp.Domain.Entities;
using System.Reflection;

namespace EmployeeApp.Domain.Services
{
    public class EmployeeService : IEmployeeService
    {
        private readonly IEmployeeRepository _employeeRepository;

        public EmployeeService(IEmployeeRepository employeeRepository)
        { 
            _employeeRepository = employeeRepository;
        }

        public async Task CreateTableAsync()
        {
            try
            {
                await _employeeRepository.CreateTableAsync();
                Console.WriteLine("Table created successfully!");

            }
            catch (Exception ex)
            {
                Console.WriteLine($"Table create failed: {ex}");
            }
        }
        public async Task AddEmployeeAsync(string fullName, string birthDate, string gender)
        {
            try
            {
                var date = DateTime.Parse(birthDate);
                var employee = Employee.Create(fullName, date, gender);

                await _employeeRepository.InsertAsync(employee);
                Console.WriteLine("Employee add successfully!");
            }
            catch (DomainException ex)
            {
                Console.WriteLine($"Create employee failed: {ex}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Add employee failed: {ex}");
            }
        }
        public async Task AddBulkEmployeesAsync(Employee[] employees)
        {
            try
            {
                await _employeeRepository.BulkInsertAsync(employees);
                Console.WriteLine("Employees add successfully!");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Add employees failed: {ex}");
            }
        }
        public async Task DisplayAllEmployeesAsync()
        {
            try
            {
                var employees = await _employeeRepository.GetAllAsync();

                foreach (var employee in employees)
                {
                    int age = employee.CalculateAge();

                    Console.WriteLine("____________________________________________________________________________________________________________");
                    Console.WriteLine($"{employee.FullName} | {employee.BirthDate:yyyy-MM-dd} | {employee.Gender} | {employee.CalculateAge()} years");
                }
                Console.WriteLine("____________________________________________________________________________________________________________");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Display employees failed: {ex}");
            }
        }
        public async Task GetMaleWithFAsync()
        {
            try
            {
                var employees = await _employeeRepository.GetMaleWithFLastNameAsync();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Add employee failed: {ex}");
            }
        }
        public async Task OptimizedGetMaleWithFAsync()
        {
            try
            {
                var employees = await _employeeRepository.OptimizedGetMaleWithFLastNameAsync();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Add employee failed: {ex}");
            }
        }
        public async Task CreateIndexAsync()
        {
            try
            {
                await _employeeRepository.CreateIndexAsync();
                Console.WriteLine($"Index created");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Create index failed: {ex}");
            }
        }
        public async Task DeleteIndexAsync()
        {
            try
            {
                await _employeeRepository.DeleteIndexAsync();
                Console.WriteLine($"Index deleted");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Delete index failed: {ex}");
            }
        }
    }
}
