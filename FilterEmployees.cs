using System;
using System.Linq;
using System.Text.Json;
using System.Collections.Generic;

public class FilterEmployee
{

    public static string FilterEmployees(IEnumerable<(string Name, int Age, string Department, decimal Salary, DateTime HireDate)> employees)
    {
        if (employees == null)
        {
            return JsonSerializer.Serialize(new
            {
                Names = new List<string>(),
                TotalSalary = 0m,
                AverageSalary = 0m,
                MinSalary = 0m,
                MaxSalary = 0m,
                Count = 0
            });
        }


        DateTime hireCutoffInclusive = new DateTime(2017, 12, 31); // örnek 5'e uyum için 2017-12-31 dahil
        var allowedDepts = new HashSet<string>(StringComparer.OrdinalIgnoreCase) { "IT", "Finance" };

        var filtered = employees
            .Where(e =>
                e.Age >= 25 && e.Age <= 40 &&
                allowedDepts.Contains(e.Department ?? string.Empty) &&
                e.Salary >= 5000m && e.Salary <= 9000m &&
                e.HireDate >= hireCutoffInclusive)
            .ToList();


        var names = filtered
            .Select(e => e.Name ?? string.Empty)
            .OrderByDescending(n => n.Length)
            .ThenBy(n => n, StringComparer.Ordinal)
            .ToList();

        int count = filtered.Count;
        decimal total = filtered.Sum(e => e.Salary);
        decimal avg = count > 0 ? decimal.Round(total / count, 2, MidpointRounding.AwayFromZero) : 0m;
        decimal min = count > 0 ? filtered.Min(e => e.Salary) : 0m;
        decimal max = count > 0 ? filtered.Max(e => e.Salary) : 0m;

        var result = new
        {
            Names = names,
            TotalSalary = total,
            AverageSalary = avg,
            MinSalary = min,
            MaxSalary = max,
            Count = count
        };

        return JsonSerializer.Serialize(result);
    }


}