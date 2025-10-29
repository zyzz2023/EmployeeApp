using EmployeeApp.Domain.Interfaces;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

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
    }
}
