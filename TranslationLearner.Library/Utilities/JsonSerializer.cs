using System.IO;
using System.Text.Json;
using System.Threading.Tasks;

namespace TranslationLearner.Library.Utilities
{
    public static class JsonSerializer
    {
        private static readonly JsonSerializerOptions options = new()
        {
            WriteIndented = true,
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase
        };

        public static string Serialize<T>(T obj)
        {
            return System.Text.Json.JsonSerializer.Serialize(obj, options);
        }

        public static T? Deserialize<T>(string json)
        {
            return System.Text.Json.JsonSerializer.Deserialize<T>(json, options);
        }

        public static async Task SerializeAsync<T>(string filePath, T obj)
        {
            await using var fileStream = File.Create(filePath);
            await System.Text.Json.JsonSerializer.SerializeAsync(fileStream, obj, options);
        }

        public static async Task<T?> DeserializeAsync<T>(string filePath)
        {
            await using var fileStream = File.OpenRead(filePath);
            return await System.Text.Json.JsonSerializer.DeserializeAsync<T>(fileStream, options);
        }
    }
}