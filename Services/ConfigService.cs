using System.Text.Json;
using Pplx.Models;

namespace Pplx.Services;

public class ConfigService
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        WriteIndented = true
    };

    private readonly string _configPath;

    public ConfigService()
    {
        var home = Environment.GetFolderPath(Environment.SpecialFolder.UserProfile);
        var configDir = Path.Combine(home, ".pplx");
        Directory.CreateDirectory(configDir);
        _configPath = Path.Combine(configDir, "config.json");
    }

    public PplxConfig Load()
    {
        if (!File.Exists(_configPath))
            return new PplxConfig();

        try
        {
            var json = File.ReadAllText(_configPath);
            return JsonSerializer.Deserialize<PplxConfig>(json, JsonOptions) ?? new PplxConfig();
        }
        catch
        {
            return new PplxConfig();
        }
    }

    public void Save(PplxConfig config)
    {
        var json = JsonSerializer.Serialize(config, JsonOptions);
        File.WriteAllText(_configPath, json);
    }
}
