using System.Linq;
using BimQaQc.Core;
using FluentAssertions;
using Xunit;

namespace BimQaQc.Core.Tests
{
    public sealed class ProjectStructureTests
    {
        [Fact]
        public void CoreAssembly_DoesNotReferenceRevitApi()
        {
            var referencedAssemblies = typeof(AssemblyMarker)
                .Assembly
                .GetReferencedAssemblies()
                .Select(assembly => assembly.Name)
                .ToList();

            referencedAssemblies.Should().NotContain("RevitAPI");
            referencedAssemblies.Should().NotContain("RevitAPIUI");
        }
    }
}
