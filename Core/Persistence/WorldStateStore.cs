using CybunnyMQ.Core.Models;
using System.Text.Json;

namespace CybunnyMQ.Core.Persistence;

internal class WorldStateStore(string path)
{
    private static readonly JsonSerializerOptions JsonOptions = new() { WriteIndented = true };
    private readonly Mutex _state = new(initiallyOwned: false, name: "Global\\CybunnyMQ.WorldStateStore");

    public WorldState Load()
    {
        _state.WaitOne();
        try
        {
            if (!File.Exists(path))
                return new();

            var json = File.ReadAllText(path);
            return JsonSerializer.Deserialize<WorldState>(json) ?? new();
        }
        finally
        {
            _state.ReleaseMutex();
        }
    }

    public void Save(WorldState state)
    {
        state.LastUpdatedUtc = DateTimeOffset.UtcNow;
        _state.WaitOne();
        try
        {
            var temp = path + ".tmp";
            var json = JsonSerializer.Serialize(state, JsonOptions);
            File.WriteAllText(temp, json);
            File.Move(temp, path, overwrite: true);
        }
        finally
        {
            _state.ReleaseMutex();
        }
    }

    /// Convenience for the common "load, mutate, save" pattern.
    public void Mutate(Action<WorldState> mutate)
    {
        var state = Load();
        mutate(state);
        Save(state);
    }
}