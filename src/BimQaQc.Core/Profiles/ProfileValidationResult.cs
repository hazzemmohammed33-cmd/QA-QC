using System.Collections.Generic;
using System.Linq;

namespace BimQaQc.Core.Profiles
{
    public sealed class ProfileValidationResult
    {
        public ProfileValidationResult(IEnumerable<string> errors)
        {
            Errors = errors.ToList();
        }

        public bool IsValid => Errors.Count == 0;

        public IReadOnlyList<string> Errors { get; }
    }
}
