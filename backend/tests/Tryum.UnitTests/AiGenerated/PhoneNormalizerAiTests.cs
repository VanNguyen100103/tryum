using Xunit;
using Tryum.Application.Common;

namespace Tryum.UnitTests.AiGenerated
{
    public class PhoneNormalizerAiTests
    {
        [Fact]
        public void TryNormalize_ValidLocalNumber_ReturnsTrueAndNormalizedE164()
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
        public void TryNormalize_ValidInternationalWithSpaces_ReturnsTrueAndNormalizedE164()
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
        public void TryNormalize_ValidInternationalWithoutPlus_ReturnsTrueAndNormalizedE164()
        {
            // Arrange
            var input = "84901234567";

            // Act
            var result = PhoneNormalizer.TryNormalize(input, out var e164);

            // Assert
            Assert.True(result);
            Assert.Equal("+84901234567", e164);
        }

        [Fact]
        public void TryNormalize_ValidInternationalWith0084Prefix_ReturnsTrueAndNormalizedE164()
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
        public void TryNormalize_NullInput_ReturnsFalse()
        {
            // Act
            var result = PhoneNormalizer.TryNormalize(null, out var e164);

            // Assert
            Assert.False(result);
            Assert.Equal(string.Empty, e164);
        }

        [Fact]
        public void TryNormalize_EmptyString_ReturnsFalse()
        {
            // Act
            var result = PhoneNormalizer.TryNormalize(string.Empty, out var e164);

            // Assert
            Assert.False(result);
            Assert.Equal(string.Empty, e164);
        }

        [Fact]
        public void TryNormalize_WhitespaceOnly_ReturnsFalse()
        {
            // Act
            var result = PhoneNormalizer.TryNormalize("   ", out var e164);

            // Assert
            Assert.False(result);
            Assert.Equal(string.Empty, e164);
        }

        [Fact]
        public void TryNormalize_NonDigitCharactersOnly_ReturnsFalse()
        {
            // Act
            var result = PhoneNormalizer.TryNormalize("abc-def", out var e164);

            // Assert
            Assert.False(result);
            Assert.Equal(string.Empty, e164);
        }

        [Fact]
        public void TryNormalize_InvalidLength_ReturnsFalse()
        {
            // Arrange
            var input = "09012345678"; // 11 digits after removing non-digits

            // Act
            var result = PhoneNormalizer.TryNormalize(input, out var e164);

            // Assert
            Assert.False(result);
            Assert.Equal(string.Empty, e164);
        }

        [Fact]
        public void TryNormalize_InvalidPrefix_ReturnsFalse()
        {
            // Arrange
            var input = "0112345678"; // starts with 01 which is not a VN mobile prefix

            // Act
            var result = PhoneNormalizer.TryNormalize(input, out var e164);

            // Assert
            Assert.False(result);
            Assert.Equal(string.Empty, e164);
        }

        [Fact]
        public void TryNormalize_InvalidMobilePrefix_ReturnsFalse()
        {
            // Arrange
            var input = "0123456789"; // prefix 2 is not allowed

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
        public void FormatForDisplay_E164WithoutPlus_ReturnsOriginalWhenLengthMismatch()
        {
            // Arrange
            var e164 = "84901234567"; // 11 characters, not 9 after stripping

            // Act
            var formatted = PhoneNormalizer.FormatForDisplay(e164);

            // Assert
            Assert.Equal(e164, formatted);
        }

        [Fact]
        public void FormatForDisplay_InvalidLength_ReturnsOriginalString()
        {
            // Arrange
            var e164 = "+84123";

            // Act
            var formatted = PhoneNormalizer.FormatForDisplay(e164);

            // Assert
            Assert.Equal(e164, formatted);
        }
    }
}
