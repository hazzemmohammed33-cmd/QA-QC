using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using BimQaQc.Core.Profiles;
using Newtonsoft.Json;
using Newtonsoft.Json.Converters;
using Newtonsoft.Json.Serialization;

namespace BimQaQc.Infrastructure.Files
{
    public sealed class ProfileFileStore
    {
        private static readonly JsonSerializerSettings SerializerSettings = new JsonSerializerSettings
        {
            Formatting = Formatting.Indented,
            MissingMemberHandling = MissingMemberHandling.Ignore,
            NullValueHandling = NullValueHandling.Ignore,
            ContractResolver = new CamelCasePropertyNamesContractResolver(),
            Converters = { new StringEnumConverter() }
        };

        private readonly string _profileDirectory;

        public ProfileFileStore(string? profileDirectory = null)
        {
            _profileDirectory = string.IsNullOrWhiteSpace(profileDirectory)
                ? Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "BimQaQc", "Profiles")
                : profileDirectory!;
        }

        public string ProfileDirectory => _profileDirectory;

        public IReadOnlyList<QaProfile> LoadAll()
        {
            if (!Directory.Exists(_profileDirectory))
            {
                return new List<QaProfile>();
            }

            return Directory.GetFiles(_profileDirectory, "*.json")
                .OrderBy(path => path, StringComparer.OrdinalIgnoreCase)
                .Select(ProfileLoader.Load)
                .Where(result => result.Success && result.Value != null)
                .Select(result => result.Value!)
                .OrderBy(profile => profile.Name, StringComparer.OrdinalIgnoreCase)
                .ToList();
        }

        public string Save(QaProfile profile)
        {
            if (profile == null)
            {
                throw new ArgumentNullException(nameof(profile));
            }

            var validation = ProfileValidator.Validate(profile);
            if (!validation.IsValid)
            {
                throw new InvalidOperationException("Profile is invalid: " + string.Join("; ", validation.Errors));
            }

            Directory.CreateDirectory(_profileDirectory);
            var path = Path.Combine(_profileDirectory, BuildFileName(profile));
            File.WriteAllText(path, JsonConvert.SerializeObject(profile, SerializerSettings));
            return path;
        }

        private static string BuildFileName(QaProfile profile)
        {
            var candidate = string.IsNullOrWhiteSpace(profile.Id)
                ? profile.Name
                : profile.Id;

            var safeName = new string(candidate
                .Trim()
                .Select(character => char.IsLetterOrDigit(character) || character == '-' || character == '_' ? character : '-')
                .ToArray());

            safeName = safeName.Trim('-');
            return string.IsNullOrWhiteSpace(safeName)
                ? "profile.json"
                : safeName + ".json";
        }
    }
}
