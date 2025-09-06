using System;
using System.Linq;
using System.Xml.Linq;
using System.Text.Json;

public class Solution
{
    public static string FilterPeopleFromXml(string xmlData)
    {
        if (string.IsNullOrWhiteSpace(xmlData))
            return JsonSerializer.Serialize(new { Names = new string[0], TotalSalary = 0, AverageSalary = 0, MaxSalary = 0, Count = 0 });

        XDocument doc = XDocument.Parse(xmlData);

        var filteredPeople = doc.Descendants("Person")
            .Select(p => new
            {
                Name = (string)p.Element("Name"),
                Age = (int)p.Element("Age"),
                Department = (string)p.Element("Department"),
                Salary = (decimal)p.Element("Salary"),
                HireDate = DateTime.Parse((string)p.Element("HireDate"))
            })
            .Where(p => p.Age > 30 && p.Department == "IT" && p.Salary > 5000 && p.HireDate.Year < 2019)
            .OrderBy(p => p.Name)
            .ToList();

        var result = new
        {
            Names = filteredPeople.Select(p => p.Name).ToArray(),
            TotalSalary = filteredPeople.Sum(p => p.Salary),
            AverageSalary = filteredPeople.Count > 0 ? Math.Round(filteredPeople.Average(p => p.Salary), 2) : 0,
            MaxSalary = filteredPeople.Count > 0 ? filteredPeople.Max(p => p.Salary) : 0,
            Count = filteredPeople.Count
        };

        return JsonSerializer.Serialize(result);
    }

    static void Main(string[] args)
    {
        string xml1 = "<People><Person><Name>Ali</Name><Age>35</Age><Department>IT</Department><Salary>6000</Salary><HireDate>2018-06-01</HireDate></Person><Person><Name>Ayşe</Name><Age>28</Age><Department>HR</Department><Salary>4500</Salary><HireDate>2020-04-15</HireDate></Person></People>";
        Console.WriteLine(FilterPeopleFromXml(xml1));
        // Çıktı: {"Names":["Ali"],"TotalSalary":6000,"AverageSalary":6000,"MaxSalary":6000,"Count":1}

        string xml2 = "<People><Person><Name>Mehmet</Name><Age>40</Age><Department>IT</Department><Salary>7500</Salary><HireDate>2017-02-01</HireDate></Person></People>";
        Console.WriteLine(FilterPeopleFromXml(xml2));
        // Çıktı: {"Names":["Mehmet"],"TotalSalary":7500,"AverageSalary":7500,"MaxSalary":7500,"Count":1}
    }
}
