using System.Text.Json.Nodes;

namespace CybunnyMQ.Core.Presentation
{
    internal class NameBank
    {
        private readonly List<string> _names;
        private readonly Random _random = new();

        public NameBank(string path)
        {
            var json = File.ReadAllText(path);
            var root = JsonNode.Parse(json) ?? throw new InvalidOperationException("pet-names.json is empty or invalid.");

            _names = [.. root["names"]!.AsArray().Select(n => n!.GetValue<string>())];
        }

        public string Random() => _names[_random.Next(_names.Count)];
    }
}
