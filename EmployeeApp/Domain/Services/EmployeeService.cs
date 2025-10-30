using EmployeeApp.Domain.Interfaces;
using EmployeeApp.Domain.Exceptions;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using EmployeeApp.Domain.Entities;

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
    }
}
