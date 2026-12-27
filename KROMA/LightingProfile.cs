using System.IO;
using System.Text.Json;

namespace KROMA;

public sealed class LightingProfile
{
    public string Name { get; set; } = "My profile";
    public string Mode { get; set; } = "Rainbow";
    public string[] Colours { get; set; } = ["#7C3AED", "#00D4FF", "#FF4D9D"];
    public double Speed { get; set; } = 1.0;
    public double Brightness { get; set; } = 1.0;

    public static string ProfileDirectory
    {
        get
        {
            string path = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "KROMA", "Profiles");
            Directory.CreateDirectory(path);
            return path;
        }
    }

    public static IEnumerable<string> ListProfiles() =>
        Directory.EnumerateFiles(ProfileDirectory, "*.json").Select(Path.GetFileNameWithoutExtension).OrderBy(x => x);

    public static void Save(LightingProfile profile)
    {
        string safeName = string.Concat(profile.Name.Where(c => char.IsLetterOrDigit(c) || c is ' ' or '-' or '_')).Trim();
        if (string.IsNullOrWhiteSpace(safeName)) safeName = "My profile";
        File.WriteAllText(Path.Combine(ProfileDirectory, safeName + ".json"),
            JsonSerializer.Serialize(profile, new JsonSerializerOptions { WriteIndented = true }));
    }

    public static LightingProfile? Load(string name)
    {
        string safeName = Path.GetFileNameWithoutExtension(name);
        string path = Path.Combine(ProfileDirectory, safeName + ".json");
        return File.Exists(path) ? JsonSerializer.Deserialize<LightingProfile>(File.ReadAllText(path)) : null;
    }
}
