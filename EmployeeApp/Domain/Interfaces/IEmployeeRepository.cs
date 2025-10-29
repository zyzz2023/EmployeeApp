using EmployeeApp.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EmployeeApp.Domain.Interfaces
{
    public interface IEmployeeRepository
    {
        Task CreateTableAsync();
        //Task<int> InsertAsync(Employee employee);
        //Task<int> BulkInsertAsync(Employee[] employees);
        //Task<List<Employee>> GetAllAsync();
        //Task<List<Employee>> GetMaleWithFLastNameAsync();
        //Task<bool> ExistsAsync(string fullName, DateTime birthDate);
    }
}
