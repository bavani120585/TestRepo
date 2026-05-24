using System;
using System.Collections.Generic;

public enum EmploymentStatus
{
    Active,
    Inactive,
    OnLeave,
    Terminated
}

public class Employee
{
    public string EmpId { get; set; }
    public string Name { get; set; }
    public string Email { get; set; }
    public string Department { get; set; }
    public decimal Salary { get; set; }
    public DateTime HireDate { get; set; }
    public EmploymentStatus Status { get; set; }

    public Employee(string empId, string name, string email, string department, decimal salary, DateTime hireDate)
    {
        EmpId = empId;
        Name = name;
        Email = email;
        Department = department;
        Salary = salary;
        HireDate = hireDate;
        Status = EmploymentStatus.Active;
    }

    public Dictionary<string, object> GetEmployeeInfo()
    {
        return new Dictionary<string, object>
        {
            { "ID", EmpId },
            { "Name", Name },
            { "Email", Email },
            { "Department", Department },
            { "Salary", Salary },
            { "Hire Date", HireDate.ToString("yyyy-MM-dd") },
            { "Status", Status.ToString() }
        };
    }

    public string UpdateSalary(decimal newSalary)
    {
        if (newSalary > 0)
        {
            Salary = newSalary;
            return $"Salary updated to {newSalary:C}";
        }
        return "Invalid salary amount";
    }

    public string UpdateDepartment(string newDepartment)
    {
        Department = newDepartment;
        return $"Department updated to {newDepartment}";
    }

    public double CalculateYearsOfService()
    {
        TimeSpan duration = DateTime.Now - HireDate;
        return Math.Round(duration.TotalDays / 365.25, 2);
    }

    public string GetEmploymentDuration()
    {
        double years = CalculateYearsOfService();
        return $"{Name} has been employed for {years} years";
    }

    public decimal CalculateAnnualBonus(decimal bonusPercentage = 10)
    {
        decimal bonus = (Salary * bonusPercentage) / 100;
        return Math.Round(bonus, 2);
    }

    public string SetStatus(EmploymentStatus status)
    {
        Status = status;
        return $"Status updated to {status}";
    }

    public string Promote(string newDepartment, decimal salaryIncreasePercentage)
    {
        Department = newDepartment;
        decimal increase = (Salary * salaryIncreasePercentage) / 100;
        Salary += increase;
        return $"Promotion successful! New department: {newDepartment}, New salary: {Salary:C}";
    }

    public bool IsActive()
    {
        return Status == EmploymentStatus.Active;
    }

    public void DisplayInfo()
    {
        Console.WriteLine($"\n--- Employee Information ---");
        Console.WriteLine($"ID: {EmpId}");
        Console.WriteLine($"Name: {Name}");
        Console.WriteLine($"Email: {Email}");
        Console.WriteLine($"Department: {Department}");
        Console.WriteLine($"Salary: {Salary:C}");
        Console.WriteLine($"Hire Date: {HireDate:yyyy-MM-dd}");
        Console.WriteLine($"Status: {Status}");
        Console.WriteLine($"Years of Service: {CalculateYearsOfService()}");
    }

    public override string ToString()
    {
        return $"Employee: {Name} ({EmpId}) - {Department} - Status: {Status}";
    }
}

// Example usage
class Program
{
    static void Main()
    {
        Employee emp1 = new Employee("EMP001", "John Doe", "john.doe@company.com", "Engineering", 75000, new DateTime(2022, 3, 15));
        Employee emp2 = new Employee("EMP002", "Jane Smith", "jane.smith@company.com", "HR", 65000, new DateTime(2021, 1, 10));

        emp1.DisplayInfo();
        Console.WriteLine($"\n{emp1.GetEmploymentDuration()}");
        Console.WriteLine($"Annual Bonus (10%): {emp1.CalculateAnnualBonus():C}");

        Console.WriteLine($"\n{emp1.Promote("Senior Engineering", 15)}");
        emp1.DisplayInfo();

        Console.WriteLine($"\n{emp2}");
        Console.WriteLine($"Is Active: {emp2.IsActive()}");
    }
}
