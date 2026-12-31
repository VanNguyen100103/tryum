using Xunit;
using Tryum.Application.Common;

namespace Tryum.UnitTests.AiGenerated
{
    public class PhoneNormalizerAiTests
    {
        [Fact]
        public void TryNormalize_ValidPlainNumber_ReturnsTrueAndNormalized()
        {
            // Arrange
            var input = "0901234567";

            // Act
            var result = PhoneNormalizer.TryNormalize(input, out var e164);

            // Assert
            Assert.True(result);
            Assert.Equal("+84901234567", e164);
        }

        [Fact]
        public void TryNormalize_ValidWithCountryCodeAndSpaces_ReturnsTrueAndNormalized()
        {
            // Arrange
            var input = "+84 901 234 567";

            // Act
            var result = PhoneNormalizer.TryNormalize(input, out var e164);

            // Assert
            Assert.True(result);
            Assert.Equal("+84901234567", e164);
        }

        [Fact]
        public void TryNormalize_ValidWithInternationalPrefix0084_ReturnsTrueAndNormalized()
        {
            // Arrange
            var input = "0084901234567";

            // Act
            var result = PhoneNormalizer.TryNormalize(input, out var e164);

            // Assert
            Assert.True(result);
            Assert.Equal("+84901234567", e164);
        }

        [Fact]
        public void TryNormalize_InvalidPrefix_ReturnsFalseAndEmptyE164()
        {
            // Arrange
            var input = "0123456789"; // starts with 01, not a valid VN mobile prefix

            // Act
            var result = PhoneNormalizer.TryNormalize(input, out var e164);

            // Assert
            Assert.False(result);
            Assert.Equal(string.Empty, e164);
        }

        [Fact]
        public void TryNormalize_NullOrWhitespace_ReturnsFalseAndEmptyE164()
        {
            // Arrange
            string? input = "   ";

            // Act
            var result = PhoneNormalizer.TryNormalize(input, out var e164);

            // Assert
            Assert.False(result);
            Assert.Equal(string.Empty, e164);
        }

        [Fact]
        public void TryNormalize_NonDigitOnly_ReturnsFalseAndEmptyE164()
        {
            // Arrange
            var input = "abc-def";

            // Act
            var result = PhoneNormalizer.TryNormalize(input, out var e164);

            // Assert
            Assert.False(result);
            Assert.Equal(string.Empty, e164);
        }

        [Fact]
        public void FormatForDisplay_ValidE164_ReturnsFormattedString()
        {
            // Arrange
            var e164 = "+84901234567";

            // Act
            var display = PhoneNormalizer.FormatForDisplay(e164);

            // Assert
            Assert.Equal("0901.234.567", display);
        }

        [Fact]
        public void FormatForDisplay_ValidWithoutPlus_ReturnsFormattedString()
        {
            // Arrange
            var e164 = "901234567";

            // Act
            var display = PhoneNormalizer.FormatForDisplay(e164);

            // Assert
            Assert.Equal("0901.234.567", display);
        }

        [Fact]
        public void FormatForDisplay_InvalidLength_ReturnsOriginalString()
        {
            // Arrange
            var e164 = "+84123";

            // Act
            var display = PhoneNormalizer.FormatForDisplay(e164);

            // Assert
            Assert.Equal(e164, display);
        }
    }
}
