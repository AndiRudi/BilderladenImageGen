namespace BilderladenImageGen.Models;

public class Person
{
    public string Klasse { get; set; } = string.Empty;
    public string Vorname { get; set; } = string.Empty;
    public string Nachname { get; set; } = string.Empty;
    public int Alter { get; set; }
    public string Geburtsdatum { get; set; } = string.Empty;
    public string Haarfarbe { get; set; } = string.Empty;
    public string Geschlecht { get; set; } = string.Empty;
    public string Bildbeschreibung { get; set; } = string.Empty;

    public string GetFolderName()
    {
        return $"{Vorname}_{Nachname}";
    }
}
