using System;
using System.IO;
using System.Text.Json;
using System.Text.Json.Serialization;

public static class SaveManager
{
    public static Save? currentSave;
    public static bool usingSave = true;

    public static void LoadSave(string playerName)
    {
        try
        {
            string saveFilePath = Path.Combine("scores", $"{playerName}.save");

            // Ensure the "scores" directory exists
            Directory.CreateDirectory("scores");

            if (File.Exists(saveFilePath))
            {
                string fileText = File.ReadAllText(saveFilePath);
                currentSave = JsonSerializer.Deserialize<Save>(fileText);
            }
            else
            {
                // Create the file if it doesn't exist and initialize a new save
                currentSave = new Save { person = playerName, highScore = 0 };
                File.WriteAllText(saveFilePath, JsonSerializer.Serialize(currentSave));
            }
            
            
            usingSave = true;
        }
        catch
        {
            usingSave = false;
        }
    }

    public static void SaveSave()
    {
        if (!usingSave || currentSave == null) return;

        try
        {
            string saveFilePath = Path.Combine("scores", $"{currentSave.person}.save");
            string jsonString = JsonSerializer.Serialize(currentSave);
            File.WriteAllText(saveFilePath, jsonString);
        }
        catch (Exception ex)
        {
            // Log the error or handle it accordingly
            Console.WriteLine($"Error saving: {ex.Message}");
        }
    }
}

public class Save
{
    public string person { get; set; } = string.Empty; // Initialize with empty string for clarity
    public int highScore { get; set; }
}
