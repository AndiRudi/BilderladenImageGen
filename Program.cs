using BilderladenImageGen.Models;
using BilderladenImageGen.Services;
using Microsoft.Extensions.Configuration;

Console.WriteLine("=== Bilderladen Image Generator ===");
Console.WriteLine();

// Load configuration
var configuration = new ConfigurationBuilder()
    .SetBasePath(Directory.GetCurrentDirectory())
    .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
    .Build();

var apiKey = configuration["OpenAI:ApiKey"];
if (string.IsNullOrEmpty(apiKey) || apiKey == "YOUR_OPENAI_API_KEY_HERE")
{
    Console.WriteLine("Error: Please set your OpenAI API key in appsettings.json");
    return;
}

var csvFilePath = configuration["CsvFilePath"] ?? "Momsen Gymnasium.csv";
var outputDirectory = configuration["OutputDirectory"] ?? "Output";

if (!File.Exists(csvFilePath))
{
    Console.WriteLine($"Error: CSV file not found at {csvFilePath}");
    return;
}

var settings = new ImageGenerationSettings
{
    TotalImagesPerPerson = int.Parse(configuration["ImageGeneration:TotalImagesPerPerson"] ?? "10"),
    GrayBackgroundCount = int.Parse(configuration["ImageGeneration:GrayBackgroundCount"] ?? "5"),
    OutsideCount = int.Parse(configuration["ImageGeneration:OutsideCount"] ?? "5"),
    ImageSize = configuration["ImageGeneration:ImageSize"] ?? "1024x1024",
    Quality = configuration["ImageGeneration:Quality"] ?? "standard"
};

// Calculate cost per image based on gpt-image-1 token-based pricing
// Approximate costs: low quality ~$0.02, medium ~$0.07, high ~$0.19 for square images
// Using medium quality as default estimate
var costPerImage = settings.ImageSize switch
{
    "1024x1024" => 0.07m,  // Medium quality square
    "1024x1792" or "1792x1024" => 0.12m,  // Medium quality portrait/landscape (larger)
    _ => 0.07m
};

Console.WriteLine($"Configuration:");
Console.WriteLine($"  CSV File: {csvFilePath}");
Console.WriteLine($"  Output Directory: {outputDirectory}");
Console.WriteLine($"  Images per person: {settings.TotalImagesPerPerson}");
Console.WriteLine($"  Gray background: {settings.GrayBackgroundCount}, Outside: {settings.OutsideCount}");
Console.WriteLine($"  Image size: {settings.ImageSize}, Quality: {settings.Quality}");
Console.WriteLine($"  Cost per image: ${costPerImage:F3}");
Console.WriteLine();

// Read persons from CSV
Console.WriteLine("Reading persons from CSV...");
var csvReader = new CsvReaderService();
var allPersons = csvReader.ReadPersonsFromCsv(csvFilePath);
Console.WriteLine($"Found {allPersons.Count} persons in CSV");

// Apply test mode filtering if enabled
var testModeEnabled = bool.Parse(configuration["TestMode:Enabled"] ?? "false");
List<Person> persons;

if (testModeEnabled)
{
    var startRow = int.Parse(configuration["TestMode:StartRow"] ?? "1");
    var endRow = int.Parse(configuration["TestMode:EndRow"] ?? "1");
    
    // Convert to 0-based index (CSV row 1 = index 0)
    var startIndex = startRow - 1;
    var endIndex = endRow - 1;
    
    if (startIndex < 0 || endIndex >= allPersons.Count || startIndex > endIndex)
    {
        Console.WriteLine($"Error: Invalid row range. CSV has {allPersons.Count} persons (rows 1-{allPersons.Count})");
        return;
    }
    
    persons = allPersons.Skip(startIndex).Take(endIndex - startIndex + 1).ToList();
    Console.WriteLine($"TEST MODE: Processing rows {startRow} to {endRow} ({persons.Count} person(s))");
}
else
{
    persons = allPersons;
    Console.WriteLine($"Processing all {persons.Count} persons");
}

var totalImages = persons.Count * settings.TotalImagesPerPerson;
var estimatedCost = totalImages * costPerImage;
Console.WriteLine($"Total images to generate: {totalImages}");
Console.WriteLine($"Estimated cost: ${estimatedCost:F2}");
Console.WriteLine();

// Generate images
var imageGenerator = new ImageGeneratorService(apiKey, settings);

Directory.CreateDirectory(outputDirectory);

var totalPersons = persons.Count;
var currentPerson = 0;
var successfulImages = 0;
var failedImages = 0;

foreach (var person in persons)
{
    currentPerson++;
    Console.WriteLine($"[{currentPerson}/{totalPersons}] Processing {person.Vorname} {person.Nachname}");
    
    try
    {
        await imageGenerator.GenerateImagesForPerson(person, outputDirectory);
        successfulImages += settings.TotalImagesPerPerson;
    }
    catch (Exception ex)
    {
        Console.WriteLine($"Error processing {person.Vorname} {person.Nachname}: {ex.Message}");
        Console.WriteLine("Continuing with next person...");
        failedImages += settings.TotalImagesPerPerson;
    }
    
    Console.WriteLine();
}

var actualCost = successfulImages * costPerImage;

Console.WriteLine("=== Image generation completed ===");
Console.WriteLine($"Images saved to: {Path.GetFullPath(outputDirectory)}");
Console.WriteLine();
Console.WriteLine($"Summary:");
Console.WriteLine($"  Successful images: {successfulImages}");
if (failedImages > 0)
{
    Console.WriteLine($"  Failed images: {failedImages}");
}
Console.WriteLine($"  Actual cost: ${actualCost:F2}");
