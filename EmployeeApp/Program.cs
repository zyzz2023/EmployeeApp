using EmployeeApp;
using EmployeeApp.Domain.Entities;
using EmployeeApp.Domain.Interfaces;
using EmployeeApp.Domain.Services;
using EmployeeApp.Infrastructure.Repositories;
using EmployeeApp.Shared.Config;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Identity.Client;

class Program
{
    private static IServiceProvider _serviceProvider;

    static async Task Main(string[] args)
    {
        if (args.Length == 0)
        {
            ShowHelp();
            return;
        }

        try
        {
            var services = new ServiceCollection();
            services.AddServices(); 
            _serviceProvider = services.BuildServiceProvider();

            await ExecuteCommandAsync(args);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }


    private static async Task ExecuteCommandAsync(string[] args)
    {
        var service = _serviceProvider.GetService<IEmployeeService>();
        var repository = _serviceProvider.GetService<IEmployeeRepository>();

        switch (args[0])
        {
            case "1":
                await service.CreateTableAsync();
                break;
            case "2":
                if (args.Length != 4)
                    throw new ArgumentException("Invalid arguments for mode 2");

                var employee = Employee.Create(args[1], DateTime.Parse(args[2]), args[3]);

                await employee.SaveAsync(repository);

                Console.WriteLine("Employee created and saved successfully!");
                break;
            case "3":
                await service.DisplayAllEmployeesAsync();
                break;
            default:
                ShowHelp();
                break;
        }
    }

    private static void ShowHelp()
    {
        Console.WriteLine("Usage: myApp <mode> [parameters]");
        Console.WriteLine("Modes:");
        Console.WriteLine("  1 - Create employees table");
        Console.WriteLine("  2 \"Full Name\" \"YYYY-MM-DD\" \"Gender\" - Add employee");
        Console.WriteLine("  3 - Display all employees");
        Console.WriteLine("  4 - Generate test data");
        Console.WriteLine("  5 - Measure query performance");
        Console.WriteLine("  6 - Optimize database and measure performance");
    }
}