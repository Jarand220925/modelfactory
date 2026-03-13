using CsvHelper;
using CsvHelper.Configuration;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using modelfactory.classes.models.temp;

namespace modelfactory.classes;

public class CsvScanner
{
    public static void FindMatchingRows(string filePath, matrikkelAdresse searchModel)
    {
        var config = new CsvConfiguration(CultureInfo.InvariantCulture)
        {
            HasHeaderRecord = true,
            Delimiter = ";"
        };

        using (var reader = new StreamReader(filePath))
        using (var csv = new CsvReader(reader, config))
        {
            // 2. Read all records into a List<matrikkelAdresse>
            var records = csv.GetRecords<matrikkelAdresse>().ToList();

            // 3. Find rows matching properties using LINQ
            var matches = records.Where(p => 
                p.adresseTekst == searchModel.adresseTekst && 
                p.east == searchModel.east
            ).ToList();

            // Display results
            foreach (var match in matches)
            {
                Console.WriteLine($"Found: {match.lokalId} - {match.adresseTekst}");
            }
        }
    }
    
    public static List<T> MakeModels<T>(string filePath, char delimiter)
    {
        List<T> models;
        var config = new CsvConfiguration(CultureInfo.InvariantCulture)
        {
            HasHeaderRecord = true,
            Delimiter = delimiter.ToString()
        };

        using (var reader = new StreamReader(filePath))
        using (var csv = new CsvReader(reader, config))
        {
            // 2. Read all records into a List<T>
            models = csv.GetRecords<T>().ToList();
            Console.WriteLine($"Models created");
        }

        return models;
    }
}