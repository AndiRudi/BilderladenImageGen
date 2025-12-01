namespace BilderladenImageGen.Models;

public class ImageGenerationSettings
{
    public int TotalImagesPerPerson { get; set; } = 10;
    public int GrayBackgroundCount { get; set; } = 5;
    public int OutsideCount { get; set; } = 5;
    public string ImageSize { get; set; } = "1024x1024";
    public string Quality { get; set; } = "standard";
}
