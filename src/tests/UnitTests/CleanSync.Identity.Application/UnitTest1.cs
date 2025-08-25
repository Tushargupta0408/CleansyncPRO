using Xunit;
using Moq;
using FluentAssertions;
using Xunit;

namespace CleanSync.Identity.Application.Tests
{
    public class UnitTest1
    {
        [Fact]
        public void SampleTest()
        {
            // Arrange
            int a = 2;
            int b = 3;

            // Act
            int result = a + b;

            // Assert
            Assert.Equal(5, result);
        }
    }
}
