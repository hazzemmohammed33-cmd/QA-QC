using System;
using System.IO;
using Newtonsoft.Json;

namespace BimQaQc.Infrastructure.Persistence
{
    public sealed class JsonFileStore
    {
        private static readonly JsonSerializerSettings SerializerSettings = new JsonSerializerSettings
        {
            Formatting = Formatting.Indented,
            NullValueHandling = NullValueHandling.Ignore
        };

        public void Write<T>(string path, T value)
        {
            if (string.IsNullOrWhiteSpace(path))
            {
                throw new ArgumentException("JSON file path is required.", nameof(path));
            }

            var directory = Path.GetDirectoryName(path);
            if (!string.IsNullOrWhiteSpace(directory))
            {
                Directory.CreateDirectory(directory);
            }

            File.WriteAllText(path, JsonConvert.SerializeObject(value, SerializerSettings));
        }

        public T? Read<T>(string path)
        {
            if (string.IsNullOrWhiteSpace(path) || !File.Exists(path))
            {
                return default;
            }

            return JsonConvert.DeserializeObject<T>(File.ReadAllText(path), SerializerSettings);
        }
    }
}
