using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using System.Text.Encodings.Web;

public class FilterEmployees
{
    public static string Execute(IEnumerable<(string Name, int Age, string Department, decimal Salary, DateTime HireDate)> employees)
    {
        var filteredEmployees = employees
            .Where(e =>
                e.Age >= 25 && e.Age <= 40 &&
                (e.Department == "IT" || e.Department == "Finance") &&
                e.Salary >= 5000 && e.Salary <= 9000 &&
                e.HireDate.Year >= 2017)
            .ToList();

        var serializerOptions = new JsonSerializerOptions
        {
            Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping
        };

        if (!filteredEmployees.Any())
        {
            return JsonSerializer.Serialize(new
            {
                Names = new List<string>(),
                TotalSalary = 0,
                AverageSalary = 0,
                MinSalary = 0,
                MaxSalary = 0,
                Count = 0
            }, serializerOptions);
        }

        var result = new
        {
            Names = filteredEmployees
                .OrderByDescending(e => e.Name.Length)
                .ThenBy(e => e.Name)
                .Select(e => e.Name)
                .ToList(),
            TotalSalary = filteredEmployees.Sum(e => e.Salary),
            AverageSalary = Math.Round(filteredEmployees.Average(e => e.Salary), 2),
            MinSalary = filteredEmployees.Min(e => e.Salary),
            MaxSalary = filteredEmployees.Max(e => e.Salary),
            Count = filteredEmployees.Count
        };

        return JsonSerializer.Serialize(result, serializerOptions);
    }
}