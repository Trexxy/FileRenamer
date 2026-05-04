using System.IO;
using System.Text.Json;
using RenameSdImagesGui.Models;

namespace RenameSdImagesGui.Services;

public class SettingsService
{
    private const int MaxHistory = 15;

    private static readonly string SettingsPath = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
        "RenameSdImagesGui",
        "settings.json");

    public AppSettings Load()
    {
        try
        {
            if (File.Exists(SettingsPath))
            {
                var json = File.ReadAllText(SettingsPath);
                return JsonSerializer.Deserialize<AppSettings>(json) ?? new AppSettings();
            }
        }
        catch { }
        return new AppSettings();
    }

    public void Save(AppSettings settings)
    {
        try
        {
            Directory.CreateDirectory(Path.GetDirectoryName(SettingsPath)!);
            File.WriteAllText(SettingsPath,
                JsonSerializer.Serialize(settings, new JsonSerializerOptions { WriteIndented = true }));
        }
        catch { }
    }

    public void PushFolder(AppSettings settings, string folder)
    {
        settings.FolderHistory.Remove(folder);
        settings.FolderHistory.Insert(0, folder);
        if (settings.FolderHistory.Count > MaxHistory)
            settings.FolderHistory.RemoveRange(MaxHistory, settings.FolderHistory.Count - MaxHistory);
        settings.LastFolder = folder;
    }
}
