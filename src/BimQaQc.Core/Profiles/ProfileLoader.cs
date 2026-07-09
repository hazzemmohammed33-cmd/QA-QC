using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using BimQaQc.Core.Contracts;
using Newtonsoft.Json;
using Newtonsoft.Json.Converters;
using Newtonsoft.Json.Serialization;

namespace BimQaQc.Core.Profiles
{
    public static class ProfileLoader
    {
        private static readonly JsonSerializerSettings SerializerSettings = new JsonSerializerSettings
        {
            MissingMemberHandling = MissingMemberHandling.Ignore,
            NullValueHandling = NullValueHandling.Include,
            ContractResolver = new CamelCasePropertyNamesContractResolver(),
            Converters = { new StringEnumConverter() }
        };

        public static OperationResult<QaProfile> Load(string path)
        {
            if (string.IsNullOrWhiteSpace(path))
            {
                return OperationResult<QaProfile>.Fail("Profile path is required.");
            }

            if (!File.Exists(path))
            {
                return OperationResult<QaProfile>.Fail("Profile file does not exist: " + path);
            }

            try
            {
                var json = File.ReadAllText(path);
                var profile = JsonConvert.DeserializeObject<QaProfile>(json, SerializerSettings);
                var validation = ProfileValidator.Validate(profile);

                if (!validation.IsValid)
                {
                    return OperationResult<QaProfile>.Fail(string.Join("; ", validation.Errors));
                }

                return OperationResult<QaProfile>.Ok(profile!);
            }
            catch (Exception exception) when (exception is JsonException || exception is IOException || exception is UnauthorizedAccessException)
            {
                return OperationResult<QaProfile>.Fail("Failed to load profile: " + exception.Message);
            }
        }

        public static OperationResult<IReadOnlyList<QaProfile>> LoadDirectory(string directoryPath)
        {
            if (string.IsNullOrWhiteSpace(directoryPath))
            {
                return OperationResult<IReadOnlyList<QaProfile>>.Fail("Profile directory is required.");
            }

            if (!Directory.Exists(directoryPath))
            {
                return OperationResult<IReadOnlyList<QaProfile>>.Fail("Profile directory does not exist: " + directoryPath);
            }

            var profiles = new List<QaProfile>();
            foreach (var path in Directory.GetFiles(directoryPath, "*.json").OrderBy(path => path, StringComparer.OrdinalIgnoreCase))
            {
                var result = Load(path);
                if (!result.Success)
                {
                    return OperationResult<IReadOnlyList<QaProfile>>.Fail(Path.GetFileName(path) + ": " + result.Message);
                }

                profiles.Add(result.Value!);
            }

            return OperationResult<IReadOnlyList<QaProfile>>.Ok(
                profiles
                    .OrderBy(profile => profile.Name, StringComparer.OrdinalIgnoreCase)
                    .ToList());
        }
    }
}
