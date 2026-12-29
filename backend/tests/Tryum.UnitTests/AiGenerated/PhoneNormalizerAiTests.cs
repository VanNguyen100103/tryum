using Xunit;
using Tryum.Application.Common;

namespace Tryum.UnitTests.AiGenerated
{
    public class PhoneNormalizerAiTests
    {
        [Fact]
        public void TryNormalize_ValidStandardNumber_ReturnsTrueAndNormalized()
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
        public void TryNormalize_ValidWithCountryCode_ReturnsTrueAndNormalized()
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
            var input = "0084 901 234 567";

            // Act
            var result = PhoneNormalizer.TryNormalize(input, out var e164);

            // Assert
            Assert.True(result);
            Assert.Equal("+84901234567", e164);
        }

        [Fact]
        public void TryNormalize_InvalidPrefix_ReturnsFalse()
        {
            // Arrange
            var input = "0123456789"; // Prefix 1 is not allowed

            // Act
            var result = PhoneNormalizer.TryNormalize(input, out var e164);

            // Assert
            Assert.False(result);
            Assert.Equal(string.Empty, e164);
        }

        [Fact]
        public void TryNormalize_NullOrWhitespace_ReturnsFalse()
        {
            // Arrange
            string input = "   ";

            // Act
            var result = PhoneNormalizer.TryNormalize(input, out var e164);

            // Assert
            Assert.False(result);
            Assert.Equal(string.Empty, e164);
        }

        [Fact]
        public void TryNormalize_EmptyDigits_ReturnsFalse()
        {
            // Arrange
            var input = "!!!";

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
            var formatted = PhoneNormalizer.FormatForDisplay(e164);

            // Assert
            Assert.Equal("0901.234.567", formatted);
        }

        [Fact]
        public void FormatForDisplay_NonE164OrInvalidLength_ReturnsOriginal()
        {
            // Arrange
            var notE164 = "84901234567"; // Does not start with +84 and length != 9 after trimming
            var shortE164 = "+841234567"; // Body length != 9

            // Act
            var result1 = PhoneNormalizer.FormatForDisplay(notE164);
            var result2 = PhoneNormalizer.FormatForDisplay(shortE164);

            // Assert
            Assert.Equal(notE164, result1);
            Assert.Equal(shortE164, result2);
        }
    }
}
