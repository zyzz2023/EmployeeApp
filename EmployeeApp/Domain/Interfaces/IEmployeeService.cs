using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using EmployeeApp.Domain.Entities;

namespace EmployeeApp.Domain.Interfaces
{
    public interface IEmployeeService
    {
        Task CreateTableAsync();
        Task AddEmployeeAsync(string fullName, string birthDate, string gender);
        Task DisplayAllEmployeesAsync();
        Task AddBulkEmployeesAsync(Employee[] employees);
        Task GetMaleWithFAsync();
        Task OptimizedGetMaleWithFAsync();
        Task CreateIndexAsync();
        Task DeleteIndexAsync();
    }
}
