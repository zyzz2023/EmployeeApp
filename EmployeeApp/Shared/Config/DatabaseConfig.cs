using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EmployeeApp.Shared.Config
{
    public class DatabaseConfig
    {
        public string ConnectionString { get; set; }

        public DatabaseConfig()
        {
            ConnectionString = "Host=localhost;Port=5432;Database=EmployeeDB;Username=postgres;Password=123456;";
        }
    }
}
