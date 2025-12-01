using System.Globalization;
using BilderladenImageGen.Models;
using CsvHelper;
using CsvHelper.Configuration;

namespace BilderladenImageGen.Services;

public class CsvReaderService
{
    public List<Person> ReadPersonsFromCsv(string filePath)
    {
        using var reader = new StreamReader(filePath);
        var config = new CsvConfiguration(CultureInfo.InvariantCulture)
        {
            Delimiter = ","
        };
        
        using var csv = new CsvReader(reader, config);
        var persons = csv.GetRecords<Person>().ToList();
        return persons;
    }
}
