using EmployeeApp.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Z.Dapper.Plus;

namespace EmployeeApp.Shared.Config
{
    public class DatabaseConfig
    {
        public string ConnectionString { get; set; }

        public DatabaseConfig()
        {
            ConnectionString = "Host=localhost;Port=5432;Database=EmployeeDB;Username=postgres;Password=123456;";

            DapperPlusManager.Entity<Employee>()
                .Table("employees");
        }
    }
}
