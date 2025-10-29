using EmployeeApp.Domain.Interfaces;
using EmployeeApp.Domain.Services;
using EmployeeApp.Infrastructure.Repositories;
using EmployeeApp.Shared.Config;
using Microsoft.Extensions.DependencyInjection;

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EmployeeApp
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddServices(
            this IServiceCollection services)
        {
            services.AddSingleton<DatabaseConfig>();

            services.AddSingleton<IEmployeeRepository, EmployeeRepository>();
            services.AddSingleton<IEmployeeService, EmployeeService>();

            return services;
        }
    }
}
