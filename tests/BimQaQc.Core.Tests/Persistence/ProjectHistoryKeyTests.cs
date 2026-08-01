using BimQaQc.Infrastructure.Persistence;
using FluentAssertions;
using Xunit;

namespace BimQaQc.Core.Tests.Persistence
{
    public sealed class ProjectHistoryKeyTests
    {
        [Fact]
        public void Create_UsesSavedFilePathSoTemplateProjectInfoIdsDoNotBleedAcrossProjects()
        {
            var first = ProjectHistoryKey.Create(
                @"C:\Projects\Hospital Tower.rvt",
                "same-template-project-info-id",
                "Project Name",
                "Hospital Tower.rvt",
                "runtime-1");
            var second = ProjectHistoryKey.Create(
                @"C:\Projects\Airport Terminal.rvt",
                "same-template-project-info-id",
                "Project Name",
                "Airport Terminal.rvt",
                "runtime-2");

            first.Should().StartWith("file-");
            second.Should().StartWith("file-");
            first.Should().NotBe(second);
        }

        [Fact]
        public void Create_UsesRuntimeDocumentIdentityForUnsavedProjects()
        {
            var first = ProjectHistoryKey.Create(
                string.Empty,
                "same-template-project-info-id",
                "Project Name",
                "Unsaved Model",
                "runtime-1");
            var second = ProjectHistoryKey.Create(
                string.Empty,
                "same-template-project-info-id",
                "Project Name",
                "Unsaved Model",
                "runtime-2");

            first.Should().StartWith("unsaved-");
            second.Should().StartWith("unsaved-");
            first.Should().NotBe(second);
        }

        [Fact]
        public void Create_KeepsSavedProjectKeyStableAcrossSessions()
        {
            var first = ProjectHistoryKey.Create(
                @"C:\Projects\Hospital Tower.rvt",
                "project-info-id",
                "Hospital Tower",
                "Hospital Tower.rvt",
                "runtime-1");
            var second = ProjectHistoryKey.Create(
                @"c:\projects\hospital tower.rvt",
                "project-info-id",
                "Hospital Tower",
                "Hospital Tower.rvt",
                "runtime-2");

            first.Should().Be(second);
        }
    }
}
