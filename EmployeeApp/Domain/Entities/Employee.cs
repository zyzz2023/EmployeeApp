using EmployeeApp.Domain.Exceptions;
using EmployeeApp.Domain.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EmployeeApp.Domain.Entities
{
    public class Employee
    {
        public Guid Id { get; private set; }
        public string FullName { get; private set; }
        public DateTime BirthDate { get; private set; }
        public string Gender { get; private set; }

        private Employee()
        {
            
        }
        private Employee(string fullName,  DateTime birthDate, string gender)
        {
            Id = Guid.NewGuid();
            FullName = fullName;
            BirthDate = birthDate;
            Gender = gender;
        }
        public static Employee Create(string fullName, DateTime birthDate, string gender)
        {
            if (string.IsNullOrWhiteSpace(fullName))
                throw new DomainException("Full name cannot be empty or null");

            if (birthDate > DateTime.Now)
                throw new DomainException("Birth date cannot be in the future");

            if (string.IsNullOrWhiteSpace(gender) || (gender != "Male" && gender != "Female"))
                throw new DomainException("Gender must be either 'Male' or 'Female'");

            return new Employee(fullName, birthDate, gender);
        }
        public async Task SaveAsync(IEmployeeRepository repository)
        {
            await repository.InsertAsync(this);
        }
        public int CalculateAge()
        {
            var today = DateTime.Today;
            var age = today.Year - BirthDate.Year;
            if (BirthDate.Date > today.AddYears(-age)) age--;
            return age;
        }
    }
}
