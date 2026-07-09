using BimQaQc.Core.Contracts;
using FluentAssertions;
using Xunit;

namespace BimQaQc.Core.Tests
{
    public sealed class OperationResultTests
    {
        [Fact]
        public void Ok_CreatesSuccessfulResult()
        {
            var result = OperationResult.Ok();

            result.Success.Should().BeTrue();
            result.Message.Should().BeNull();
        }

        [Fact]
        public void Fail_CreatesRecoverableFailureWithMessage()
        {
            var result = OperationResult.Fail("Open a project before running this tool.");

            result.Success.Should().BeFalse();
            result.Message.Should().Be("Open a project before running this tool.");
        }

        [Fact]
        public void GenericOk_CarriesValue()
        {
            var result = OperationResult<int>.Ok(42);

            result.Success.Should().BeTrue();
            result.Value.Should().Be(42);
            result.Message.Should().BeNull();
        }
    }
}
