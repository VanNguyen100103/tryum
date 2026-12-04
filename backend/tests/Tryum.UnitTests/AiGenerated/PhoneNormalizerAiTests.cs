using Xunit;
using Tryum.Application.Common;

namespace Tryum.UnitTests.AiGenerated
{
    public class PhoneNormalizerAiTests
    {
        [Fact]
        public void TryNormalize_ValidLocalNumber_ReturnsTrueAndCorrectE164()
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
        public void TryNormalize_ValidInternationalNumber_ReturnsTrueAndCorrectE164()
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
        public void TryNormalize_ValidWith0084Prefix_ReturnsTrueAndCorrectE164()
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
        public void TryNormalize_InvalidPrefix_ReturnsFalseAndEmptyE164()
        {
            // Arrange
            var input = "0123456789";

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
            string? input = null;

            // Act
            var resultNull = PhoneNormalizer.TryNormalize(input, out var e164Null);
            var resultWhite = PhoneNormalizer.TryNormalize("   ", out var e164White);

            // Assert
            Assert.False(resultNull);
            Assert.Equal(string.Empty, e164Null);
            Assert.False(resultWhite);
            Assert.Equal(string.Empty, e164White);
        }

        [Fact]
        public void TryNormalize_NonDigitInput_ReturnsFalseAndEmptyE164()
        {
            // Arrange
            var input = "abc";

            // Act
            var result = PhoneNormalizer.TryNormalize(input, out var e164);

            // Assert
            Assert.False(result);
            Assert.Equal(string.Empty, e164);
        }

        [Fact]
        public void FormatForDisplay_E164Input_ReturnsFormattedString()
        {
            // Arrange
            var e164 = "+84901234567";

            // Act
            var formatted = PhoneNormalizer.FormatForDisplay(e164);

            // Assert
            Assert.Equal("0901.234.567", formatted);
        }

        [Fact]
        public void FormatForDisplay_NonPrefixedInput_ReturnsFormattedString()
        {
            // Arrange
            var e164 = "901234567";

            // Act
            var formatted = PhoneNormalizer.FormatForDisplay(e164);

            // Assert
            Assert.Equal("0901.234.567", formatted);
        }

        [Fact]
        public void FormatForDisplay_InvalidLength_ReturnsOriginalString()
        {
            // Arrange
            var input = "+8412345";

            // Act
            var result = PhoneNormalizer.FormatForDisplay(input);

            // Assert
            Assert.Equal(input, result);
        }

        [Fact]
        public void FormatForDisplay_NullInput_ThrowsNullReferenceException()
        {
            // Arrange
            string? input = null;

            // Act & Assert
            Assert.Throws<NullReferenceException>(() => PhoneNormalizer.FormatForDisplay(input!));
        }
    }
}
