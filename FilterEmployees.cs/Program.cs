using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;

public class Solution
{
    public static string FilterEmployees(IEnumerable<(string Name, int Age, string Department, decimal Salary, DateTime HireDate)> employees)
    {
        var filtered = employees
            .Where(e => e.Age >= 25 && e.Age <= 40)
            .Where(e => e.Department == "IT" || e.Department == "Finance")
            .Where(e => e.Salary >= 5000 && e.Salary <= 9000)
            .Where(e => e.HireDate > new DateTime(2017, 1, 1))
            .ToList();

        var names = filtered
            .OrderByDescending(e => e.Name.Length)
            .ThenBy(e => e.Name)
            .Select(e => e.Name)
            .ToList();

        decimal totalSalary = filtered.Sum(e => e.Salary);
        decimal avgSalary = filtered.Count > 0 ? Math.Round(filtered.Average(e => e.Salary), 2) : 0;
        decimal minSalary = filtered.Count > 0 ? filtered.Min(e => e.Salary) : 0;
        decimal maxSalary = filtered.Count > 0 ? filtered.Max(e => e.Salary) : 0;
        int count = filtered.Count;

        var result = new
        {
            Names = names,
            TotalSalary = totalSalary,
            AverageSalary = avgSalary,
            MinSalary = minSalary,
            MaxSalary = maxSalary,
            Count = count
        };

        return JsonSerializer.Serialize(result);
    }

    // Programın giriş noktası
    public static void Main()
    {
        var employees = new List<(string Name, int Age, string Department, decimal Salary, DateTime HireDate)>
        {
            ("Ali", 30, "IT", 6000m, new DateTime(2018, 5, 1)),
            ("Ayşe", 35, "Finance", 8500m, new DateTime(2019, 3, 15)),
            ("Veli", 28, "IT", 7000m, new DateTime(2020, 1, 1))
        };

        string result = FilterEmployees(employees);
        Console.WriteLine(result);
    }
}
