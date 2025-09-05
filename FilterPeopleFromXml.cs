using System;
using System.Linq;
using System.Xml.Linq;
using System.Text.Json;
using System.Collections.Generic;
public class FilterPeopleFromXml
{
    public static string FilterPeopleFromXml(string xmlData)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(xmlData))
                return JsonSerializer.Serialize(new { Names = new List<string>(), TotalSalary = 0, AverageSalary = 0, MaxSalary = 0, Count = 0 });

            var doc = XDocument.Parse(xmlData);
            var cutOff = new DateTime(2019, 1, 1);

            var filtered = doc.Root?
                .Elements("Person")
                .Select(p => new
                {
                    Name = (string?)p.Element("Name") ?? "",
                    Age = (int?)p.Element("Age") ?? 0,
                    Department = (string?)p.Element("Department") ?? "",
                    Salary = (int?)p.Element("Salary") ?? 0,
                    HireDate = (DateTime?)p.Element("HireDate") ?? DateTime.MinValue
                })
                .Where(x => x.Age > 30
                            && string.Equals(x.Department, "IT", StringComparison.OrdinalIgnoreCase)
                            && x.Salary > 5000
                            && x.HireDate < cutOff)
                .ToList() ?? new List<dynamic>();

            var names = filtered.Select(x => x.Name).OrderBy(n => n).ToList();
            int count = filtered.Count;
            int total = filtered.Sum(x => x.Salary);
            int max = count > 0 ? filtered.Max(x => x.Salary) : 0;
            int avg = count > 0 ? total / count : 0;

            var result = new { Names = names, TotalSalary = total, AverageSalary = avg, MaxSalary = max, Count = count };
            return JsonSerializer.Serialize(result);
        }
        catch
        {

            return JsonSerializer.Serialize(new { Names = new List<string>(), TotalSalary = 0, AverageSalary = 0, MaxSalary = 0, Count = 0 });
        }
    }
}