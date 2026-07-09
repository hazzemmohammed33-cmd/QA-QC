using BimQaQc.Core.Scanning;
using FluentAssertions;
using Xunit;

namespace BimQaQc.Core.Tests.Scanning
{
    public sealed class ElementSnapshotTests
    {
        [Fact]
        public void GetParameter_ReturnsInstanceValueIgnoringCase()
        {
            var snapshot = new ElementSnapshot
            {
                ElementId = 42,
                UniqueId = "abc-123",
                Category = "Doors",
                Name = "Door 01"
            };
            snapshot.Parameters["Mark"] = "D-001";

            snapshot.GetParameter("mark").Should().Be("D-001");
        }

        [Fact]
        public void GetParameter_ReturnsNullForMissingName()
        {
            var snapshot = new ElementSnapshot();

            snapshot.GetParameter("Missing").Should().BeNull();
        }
    }
}
