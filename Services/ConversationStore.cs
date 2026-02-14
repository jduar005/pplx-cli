using System.Text.Json;
using Pplx.Models;

namespace Pplx.Services;

public class ConversationStore
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        WriteIndented = true
    };

    private readonly string _conversationsDir;

    public ConversationStore()
    {
        var home = Environment.GetFolderPath(Environment.SpecialFolder.UserProfile);
        _conversationsDir = Path.Combine(home, ".pplx", "conversations");
        Directory.CreateDirectory(_conversationsDir);
    }

    public Conversation? Load(string name)
    {
        var path = GetPath(name);
        if (!File.Exists(path))
            return null;

        var json = File.ReadAllText(path);
        return JsonSerializer.Deserialize<Conversation>(json, JsonOptions);
    }

    public void Save(Conversation conversation)
    {
        conversation.UpdatedAt = DateTime.UtcNow;
        var json = JsonSerializer.Serialize(conversation, JsonOptions);
        File.WriteAllText(GetPath(conversation.Name), json);
    }

    public List<Conversation> ListAll()
    {
        var conversations = new List<Conversation>();
        if (!Directory.Exists(_conversationsDir))
            return conversations;

        foreach (var file in Directory.GetFiles(_conversationsDir, "*.json"))
        {
            try
            {
                var json = File.ReadAllText(file);
                var conv = JsonSerializer.Deserialize<Conversation>(json, JsonOptions);
                if (conv != null)
                    conversations.Add(conv);
            }
            catch
            {
                // Skip malformed files
            }
        }

        return conversations.OrderByDescending(c => c.UpdatedAt).ToList();
    }

    public bool Delete(string name)
    {
        var path = GetPath(name);
        if (!File.Exists(path))
            return false;

        File.Delete(path);
        return true;
    }

    public bool Exists(string name) => File.Exists(GetPath(name));

    private string GetPath(string name) => Path.Combine(_conversationsDir, $"{name}.json");
}
