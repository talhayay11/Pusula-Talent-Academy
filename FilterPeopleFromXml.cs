using System;
using System.Globalization;
using System.Linq;
using System.Text.Json;
using System.Xml.Linq;

public class FilterPeopleFromXml
{
    public static string Execute(string xmlData)
    {
        XDocument doc = XDocument.Parse(xmlData);

        var filteredPeople = doc.Descendants("Person")
            .Select(p => new
            {
                Name = p.Element("Name")?.Value,
                Age = int.Parse(p.Element("Age")?.Value ?? "0"),
                Department = p.Element("Department")?.Value,
                Salary = decimal.Parse(p.Element("Salary")?.Value ?? "0", CultureInfo.InvariantCulture),
                HireDate = DateTime.Parse(p.Element("HireDate")?.Value ?? "1/1/0001")
            })
            .Where(p =>
                p.Age > 30 &&
                p.Department == "IT" &&
                p.Salary > 5000 &&
                p.HireDate.Year < 2019)
            .ToList();
        
        if (!filteredPeople.Any())
        {
            return JsonSerializer.Serialize(new
            {
                Names = new List<string>(),
                TotalSalary = 0,
                AverageSalary = 0,
                MaxSalary = 0,
                Count = 0
            });
        }
        
        var result = new
        {
            Names = filteredPeople.Select(p => p.Name).OrderBy(name => name).ToList(),
            TotalSalary = filteredPeople.Sum(p => p.Salary),
            AverageSalary = filteredPeople.Average(p => p.Salary),
            MaxSalary = filteredPeople.Max(p => p.Salary),
            Count = filteredPeople.Count
        };

        return JsonSerializer.Serialize(result);
    }
}