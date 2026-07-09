using BimQaQc.Core.Issues;
using BimQaQc.Core.Scanning;

namespace BimQaQc.Core.Fixes
{
    public interface IFixProvider
    {
        bool CanFix(QaIssue issue);

        FixPreview GeneratePreview(QaIssue issue, ElementSnapshot snapshot);

        FixResult Apply(FixPreview preview);
    }
}
