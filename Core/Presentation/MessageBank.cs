using System.Text.Json.Nodes;

namespace CybunnyMQ.Core.Presentation;

public class MessageBank {
    private readonly JsonNode _file;
    private readonly Random _random = new();

    public MessageBank(string path) {
        var json = File.ReadAllText(path);
        _file = JsonNode.Parse(json) ?? throw new Exception("Failed to parse JSON file.");
    }

    public string Introduction => _file["introduction"]?.ToString() ?? throw new Exception("Missing 'introduction' in JSON file.");

    public string Random(string persona, string situation, params object[] args) {
        var array = _file["personas"]?[persona]?[situation]?.AsArray()
            ?? throw new InvalidOperationException($"No messages found for personas.{persona}.{situation}");

        if (array.Count == 0)
            throw new InvalidOperationException($"personas.{persona}.{situation} has no messages.");

        var index = _random.Next(array.Count);
        var template = array[index]!.GetValue<string>();

        return Format(template, args);
    }

    private static string Format(string template, object[] args) {
        for (var i = 0; i < args.Length; i++) {
            template = template.Replace($"${i}", args[i]?.ToString() ?? string.Empty);
        }
        return template;
    }
}