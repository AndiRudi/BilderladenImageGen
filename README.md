# Bilderladen Image Generator

A .NET console application that generates portrait images of people using OpenAI's GPT-4o Image Generation (gpt-image-1) API based on descriptions from a CSV file. This is the same state-of-the-art model that powers image generation in ChatGPT, providing photorealistic results.

## Features

- Reads person descriptions from a CSV file
- Generates 10 unique images per person (configurable)
- Creates 5 images with gray studio background and 5 images with outdoor setting (configurable)
- Each image has unique variations (different poses, angles, expressions)
- Organizes images in person-specific folders
- Fully configurable via appsettings.json

## Prerequisites

- .NET 10.0 SDK or later
- OpenAI API key with access to gpt-image-1 (GPT-4o Image Generation)
  - Note: Some organizations may need to verify their account before using this model

## Setup

1. **Configure your OpenAI API key**

   Edit `appsettings.json` and replace `YOUR_OPENAI_API_KEY_HERE` with your actual OpenAI API key:

   ```json
   {
     "OpenAI": {
       "ApiKey": "sk-your-actual-api-key-here"
     }
   }
   ```

2. **Prepare your CSV file**

   Ensure your CSV file is in the project directory. The default file name is `Momsen Gymnasium.csv`, but you can change this in `appsettings.json`.

   CSV format:
   ```
   Klasse,Vorname,Nachname,Alter,Geburtsdatum,Haarfarbe,Geschlecht,Bildbeschreibung
   10a,Lara,Hoffmeister,15,2010-01-14,Braun,Weiblich,15 Jahre; mittellange braune Haare; warmes Lächeln...
   ```

## Configuration

Edit `appsettings.json` to customize the image generation:

```json
{
  "OpenAI": {
    "ApiKey": "YOUR_OPENAI_API_KEY_HERE"
  },
  "ImageGeneration": {
    "TotalImagesPerPerson": 10,
    "GrayBackgroundCount": 5,
    "OutsideCount": 5,
    "ImageSize": "1024x1024",
    "Quality": "standard"
  },
  "CsvFilePath": "Momsen Gymnasium.csv",
  "OutputDirectory": "Output",
  "TestMode": {
    "Enabled": false,
    "StartRow": 1,
    "EndRow": 1
  }
}
```

### Configuration Options

- **TotalImagesPerPerson**: Total number of images to generate per person (should equal GrayBackgroundCount + OutsideCount)
- **GrayBackgroundCount**: Number of images with gray studio background
- **OutsideCount**: Number of images with outdoor setting
- **ImageSize**: Image dimensions (options: "1024x1024", "1024x1792", "1792x1024")
- **Quality**: Image quality (options: "standard", "hd")
- **CsvFilePath**: Path to the CSV file containing person data
- **OutputDirectory**: Directory where generated images will be saved
- **TestMode.Enabled**: Enable test mode to process only specific rows (true/false)
- **TestMode.StartRow**: First row to process (1-based index, row 1 is the first person)
- **TestMode.EndRow**: Last row to process (inclusive)

## Usage

### Normal Mode (Process All Persons)

Run the application:

```bash
dotnet run
```

Or build and run:

```bash
dotnet build
dotnet run
```

### Test Mode (Process Specific Rows)

To test with only specific persons, edit `appsettings.json` and enable test mode:

```json
"TestMode": {
  "Enabled": true,
  "StartRow": 1,
  "EndRow": 2
}
```

This will process only rows 1-2 (first two persons). Then run:

```bash
dotnet run
```

**Examples:**
- Process only the first person: `"StartRow": 1, "EndRow": 1`
- Process persons 5-10: `"StartRow": 5, "EndRow": 10`
- Process only person 20: `"StartRow": 20, "EndRow": 20`

The application will:
1. Read the CSV file
2. Create an output directory
3. For each person:
   - Create a folder named `Vorname_Nachname`
   - Generate 5 images with gray background (named `gray_background_1.png` to `gray_background_5.png`)
   - Generate 5 images with outdoor setting (named `outside_1.png` to `outside_5.png`)

## Output Structure

```
Output/
├── Lara_Hoffmeister/
│   ├── gray_background_1.png
│   ├── gray_background_2.png
│   ├── gray_background_3.png
│   ├── gray_background_4.png
│   ├── gray_background_5.png
│   ├── outside_1.png
│   ├── outside_2.png
│   ├── outside_3.png
│   ├── outside_4.png
│   └── outside_5.png
├── Jonas_Mertens/
│   └── ...
└── ...
```

## Important Notes

- **Model**: Uses gpt-image-1 (GPT-4o Image Generation) - the same photorealistic model as ChatGPT
- **API Costs**: gpt-image-1 uses token-based pricing. Approximate costs per 1024x1024 image:
  - Low quality: ~$0.02
  - Medium quality: ~$0.07 (default estimate)
  - High quality: ~$0.19
  - For 410 images at medium quality: ~$28.70 total
- **Quality**: The application will display estimated cost before generation starts
- **Rate Limits**: OpenAI has rate limits. The application handles errors gracefully and continues with the next person if one fails.
- **Processing Time**: Generating images takes time. Each image typically takes 10-30 seconds to generate.
- **Error Handling**: If an error occurs for a person, the application logs it and continues with the next person.
- **Photorealism**: gpt-image-1 produces significantly more photorealistic images compared to DALL-E 3

## Troubleshooting

**Error: "Please set your OpenAI API key in appsettings.json"**
- Make sure you've replaced `YOUR_OPENAI_API_KEY_HERE` with your actual API key

**Error: "CSV file not found"**
- Verify the CSV file exists in the specified path
- Check the `CsvFilePath` setting in `appsettings.json`

**API Rate Limit Errors**
- OpenAI has rate limits for image generation
- Consider adding delays between requests or processing in smaller batches
