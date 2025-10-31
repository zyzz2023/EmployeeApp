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
    private static readonly Random _random = new Random();
    private static readonly string[] _maleFirstNames = { "John", "Michael", "David", "Robert", "James", "William", "Richard", "Thomas", "Charles", "Daniel" };
    private static readonly string[] _femaleFirstNames = { "Mary", "Jennifer", "Lisa", "Susan", "Margaret", "Nancy", "Karen", "Betty", "Helen", "Sandra" };
    private static readonly string[] _lastNames = {
    "Smith", "Johnson", "Williams", "Brown", "Jones", "Garcia", "Miller", "Davis", "Rodriguez", "Martinez",
    "Hernandez", "Lopez", "Gonzalez", "Wilson", "Anderson", "Thomas", "Taylor", "Moore", "Jackson", "Martin", "Finley"};
    private static readonly string[] _fLastNames = {
    "Fisher", "Fletcher", "Ford", "Foster", "Fox", "Franklin", "Freeman", "Frost", "Farmer", "Fields",
    "Fleming", "Flowers", "Forbes", "Fowler", "Francis", "French", "Fulton", "Fitzgerald", "Ferguson", "Finley"};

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
                { 
                    await service.CreateTableAsync(); 
                }
                break;
            case "2":
                {
                    if (args.Length != 4)
                    throw new ArgumentException("Invalid arguments for mode 2");

                    var employee = Employee.Create(args[1], DateTime.Parse(args[2]), args[3]);

                    await employee.SaveAsync(repository);

                    Console.WriteLine("Employee created and saved successfully!");
                }
                break;
            case "3":
                {
                    await service.DisplayAllEmployeesAsync();
                }
                break;
            case "4":
                await GenerateTestDataAsync(service);
                break;
            case "5":
                {
                    var stopwatch = System.Diagnostics.Stopwatch.StartNew();
                    Console.WriteLine($"start getting male with 'F'");

                    await service.GetMaleWithFAsync();

                    stopwatch.Stop();
                    Console.WriteLine($"Get male with 'F' completed in {stopwatch.Elapsed.TotalSeconds:F2} seconds");
                }
                break;
            case "6":
                {
                    await service.CreateIndexAsync();

                    var stopwatch = System.Diagnostics.Stopwatch.StartNew();
                    Console.WriteLine($"start optimized getting male with 'F'");

                    await service.OptimizedGetMaleWithFAsync();

                    stopwatch.Stop();
                    Console.WriteLine($"Optimized get male with 'F' completed in {stopwatch.Elapsed.TotalSeconds:F2} seconds");

                    await service.DeleteIndexAsync();
                }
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
    private static async Task GenerateTestDataAsync(IEmployeeService service)
    {
        const int totalRecords = 1000000;
        const int maleFRecords = 100;
        const int batchSize = 10000; // Размер отправляемого за один раз пакета

        Console.WriteLine("Starting test data generation...");
        var stopwatch = System.Diagnostics.Stopwatch.StartNew();

        var allEmployees = new List<Employee>();

        for (int i = 0; i < totalRecords; i++)
        {
            if (i % 100000 == 0)
                Console.WriteLine($"Generated {i}/{totalRecords} records...");

            allEmployees.Add(Employee.Create(
                GenerateRandomName(),
                GenerateRandomBirthDate(),
                GenerateRandomGender()
            ));
        }

        for (int i = 0; i < maleFRecords; i++)
        {
            allEmployees.Add(Employee.Create(
                GenerateFLastName(),
                GenerateRandomBirthDate(),
                "Male"
            ));
        }

        Console.WriteLine($"Object generation completed");
        Console.WriteLine("Starting bulk insert...");

        for (int i = 0; i < allEmployees.Count; i += batchSize)
        {
            var batch = allEmployees.Skip(i).Take(batchSize).ToArray();
            await service.AddBulkEmployeesAsync(batch);

            if (i % 100000 == 0)
                Console.WriteLine($"Inserted {i + batchSize}/{allEmployees.Count} records...");
        }

        stopwatch.Stop();
        Console.WriteLine($"✅ Test data generation completed in {stopwatch.Elapsed.TotalSeconds:F2} seconds");
    }
    private static string GenerateRandomName()
    {
        var gender = _random.Next(2) == 0 ? "Male" : "Female";
        var firstNames = gender == "Male" ? _maleFirstNames : _femaleFirstNames;

        var firstName = firstNames[_random.Next(firstNames.Length)];
        var middleName = firstNames[_random.Next(firstNames.Length)];
        var lastName = _lastNames[_random.Next(_lastNames.Length)];

        return $"{lastName} {firstName} {middleName}";
    }

    private static string GenerateFLastName()
    {
        var firstNames = _maleFirstNames; 
        var firstName = firstNames[_random.Next(firstNames.Length)];
        var middleName = firstNames[_random.Next(firstNames.Length)];
        var lastName = _fLastNames[_random.Next(_fLastNames.Length)];

        return $"{lastName} {firstName} {middleName}";
    }

    private static DateTime GenerateRandomBirthDate()
    {
        var startDate = new DateTime(1950, 1, 1);
        var endDate = new DateTime(2005, 12, 31);
        var range = (endDate - startDate).Days;

        return startDate.AddDays(_random.Next(range));
    }

    private static string GenerateRandomGender()
    {
        return _random.Next(2) == 0 ? "Male" : "Female";
    }
}