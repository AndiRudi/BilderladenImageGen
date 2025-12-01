using BilderladenImageGen.Models;
using OpenAI.Images;

namespace BilderladenImageGen.Services;

public class ImageGeneratorService
{
    private readonly ImageClient _imageClient;
    private readonly ImageGenerationSettings _settings;

    public ImageGeneratorService(string apiKey, ImageGenerationSettings settings)
    {
        // Use gpt-image-1 for better photorealistic quality (same model as ChatGPT uses)
        _imageClient = new ImageClient("gpt-image-1", apiKey);
        _settings = settings;
    }

    public async Task GenerateImagesForPerson(Person person, string outputDirectory)
    {
        var personFolder = Path.Combine(outputDirectory, person.GetFolderName());
        Directory.CreateDirectory(personFolder);

        Console.WriteLine($"Generating images for {person.Vorname} {person.Nachname}...");

        // Generate gray background images
        for (int i = 0; i < _settings.GrayBackgroundCount; i++)
        {
            var prompt = BuildPrompt(person, "gray studio background", i);
            var fileName = $"gray_background_{i + 1}.png";
            await GenerateAndSaveImage(prompt, personFolder, fileName);
            Console.WriteLine($"  Generated {fileName}");
        }

        // Generate outside images
        for (int i = 0; i < _settings.OutsideCount; i++)
        {
            var prompt = BuildPrompt(person, "outside in natural daylight", i);
            var fileName = $"outside_{i + 1}.png";
            await GenerateAndSaveImage(prompt, personFolder, fileName);
            Console.WriteLine($"  Generated {fileName}");
        }

        Console.WriteLine($"Completed {person.Vorname} {person.Nachname}");
    }

    private string BuildPrompt(Person person, string backgroundDescription, int variation)
    {
        // Build a varied prompt based on the person's description and variation index
        var baseDescription = person.Bildbeschreibung;
        
        // Add variety through different poses, angles, and expressions
        var variations = new[]
        {
            "looking directly at camera with natural expression",
            "slight genuine smile, head turned slightly to the left",
            "serious but relaxed expression, looking slightly up",
            "gentle authentic smile, head tilted slightly",
            "neutral expression, looking slightly to the right",
            "warm natural smile, relaxed posture",
            "thoughtful expression, eyes gazing softly",
            "friendly natural expression, shoulders slightly angled",
            "calm demeanor, slight head tilt to the right",
            "confident expression, direct engaging gaze"
        };

        var variationText = variations[variation % variations.Length];

        // Optimized prompt for gpt-image-1 (photorealistic by default, better instruction following)
        return $"A photorealistic portrait photograph of a real person: {baseDescription} {variationText}. " +
               $"Background: {backgroundDescription}. " +
               $"Professional photography style with natural lighting, shot with a high-quality camera. " +
               $"The person should look completely real and lifelike, like an actual school portrait photo.";
    }

    private async Task GenerateAndSaveImage(string prompt, string folder, string fileName)
    {
        try
        {
            var options = new ImageGenerationOptions
            {
                Size = ParseImageSize(_settings.ImageSize)
                // Note: gpt-image-1 doesn't use quality parameter like DALL-E 3
                // Quality is controlled via the prompt and is high by default
            };

            var result = await _imageClient.GenerateImageAsync(prompt, options);
            var imageUri = result.Value.ImageUri;

            // Download the image
            using var httpClient = new HttpClient();
            var imageBytes = await httpClient.GetByteArrayAsync(imageUri);
            
            // Save to file
            var filePath = Path.Combine(folder, fileName);
            await File.WriteAllBytesAsync(filePath, imageBytes);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error generating image {fileName}: {ex.Message}");
            throw;
        }
    }

    private GeneratedImageSize ParseImageSize(string size)
    {
        return size switch
        {
            "1024x1024" => GeneratedImageSize.W1024xH1024,
            "1024x1792" => GeneratedImageSize.W1024xH1792,
            "1792x1024" => GeneratedImageSize.W1792xH1024,
            _ => GeneratedImageSize.W1024xH1024
        };
    }

    private GeneratedImageQuality ParseQuality(string quality)
    {
        return quality.ToLower() switch
        {
            "hd" => GeneratedImageQuality.High,
            "standard" => GeneratedImageQuality.Standard,
            _ => GeneratedImageQuality.Standard
        };
    }
}
