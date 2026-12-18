using Xunit;
using Tryum.Application.Common;

namespace Tryum.UnitTests.AiGenerated
{
    public class PhoneNormalizerAiTests
    {
        [Fact]
        public void TryNormalize_ReturnsTrueAndNormalized_E164_ForStandardLocalNumber()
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
        public void TryNormalize_ReturnsTrueAndNormalized_E164_ForInternationalWithSpaces()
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
        public void TryNormalize_ReturnsTrueAndNormalized_E164_ForInternationalWithoutPlus()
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
        public void TryNormalize_ReturnsTrueAndNormalized_E164_ForInternationalWith0084Prefix()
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
        public void TryNormalize_ReturnsFalse_ForNullInput()
        {
            // Act
            var result = PhoneNormalizer.TryNormalize(null, out var e164);

            // Assert
            Assert.False(result);
            Assert.Equal(string.Empty, e164);
        }

        [Fact]
        public void TryNormalize_ReturnsFalse_ForEmptyString()
        {
            // Act
            var result = PhoneNormalizer.TryNormalize(string.Empty, out var e164);

            // Assert
            Assert.False(result);
            Assert.Equal(string.Empty, e164);
        }

        [Fact]
        public void TryNormalize_ReturnsFalse_ForWhitespaceOnly()
        {
            // Act
            var result = PhoneNormalizer.TryNormalize("   ", out var e164);

            // Assert
            Assert.False(result);
            Assert.Equal(string.Empty, e164);
        }

        [Fact]
        public void TryNormalize_ReturnsFalse_ForNonDigitCharactersOnly()
        {
            // Act
            var result = PhoneNormalizer.TryNormalize("abc-def-ghij", out var e164);

            // Assert
            Assert.False(result);
            Assert.Equal(string.Empty, e164);
        }

        [Fact]
        public void TryNormalize_ReturnsFalse_ForInvalidPrefix()
        {
            // Arrange
            var input = "0123456789"; // 01 is not a valid VN mobile prefix

            // Act
            var result = PhoneNormalizer.TryNormalize(input, out var e164);

            // Assert
            Assert.False(result);
            Assert.Equal(string.Empty, e164);
        }

        [Fact]
        public void TryNormalize_ReturnsFalse_ForTooShortNumber()
        {
            // Arrange
            var input = "090123456"; // 9 digits only

            // Act
            var result = PhoneNormalizer.TryNormalize(input, out var e164);

            // Assert
            Assert.False(result);
            Assert.Equal(string.Empty, e164);
        }

        [Fact]
        public void TryNormalize_ReturnsFalse_ForTooLongNumber()
        {
            // Arrange
            var input = "09012345678"; // 11 digits starting with 0

            // Act
            var result = PhoneNormalizer.TryNormalize(input, out var e164);

            // Assert
            Assert.False(result);
            Assert.Equal(string.Empty, e164);
        }

        [Fact]
        public void FormatForDisplay_ReturnsFormattedString_ForValidE164()
        {
            // Arrange
            var e164 = "+84901234567";

            // Act
            var display = PhoneNormalizer.FormatForDisplay(e164);

            // Assert
            Assert.Equal("0901.234.567", display);
        }

        [Fact]
        public void FormatForDisplay_ReturnsOriginal_WhenBodyLengthIsNotNine()
        {
            // Arrange
            var e164 = "+841234567"; // only 8 digits after +84

            // Act
            var display = PhoneNormalizer.FormatForDisplay(e164);

            // Assert
            Assert.Equal(e164, display);
        }

        [Fact]
        public void FormatForDisplay_ReturnsOriginal_WhenMissingPlus84Prefix()
        {
            // Arrange
            var e164 = "84901234567"; // missing '+'

            // Act
            var display = PhoneNormalizer.FormatForDisplay(e164);

            // Assert
            // Body will be the full string because it doesn't start with "+84"
            Assert.Equal(e164, display);
        }
    }
}
