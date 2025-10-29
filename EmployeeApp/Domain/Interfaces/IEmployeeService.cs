using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EmployeeApp.Domain.Interfaces
{
    public interface IEmployeeService
    {
        Task CreateTableAsync();
        //Task AddEmployeeAsync(string fullName, string birthDate, string gender);
        //Task DisplayAllEmployeesAsync();
        //Task GenerateTestDataAsync();
        //Task<TimeSpan> MeasureQueryPerformanceAsync();
        //Task<TimeSpan> MeasureOptimizedQueryPerformanceAsync();
    }
}
