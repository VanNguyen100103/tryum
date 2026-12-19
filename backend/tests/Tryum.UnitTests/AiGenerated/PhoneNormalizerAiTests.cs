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
        public void TryNormalize_ValidWith0084Prefix_ReturnsTrueAndNormalizedE164()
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
            var input = "0123456789"; // starts with 0 but prefix 1 is not allowed

            // Act
            var result = PhoneNormalizer.TryNormalize(input, out var e164);

            // Assert
            Assert.False(result);
            Assert.Equal(string.Empty, e164);
        }

        [Fact]
        public void TryNormalize_TooShortNumber_ReturnsFalseAndEmptyE164()
        {
            // Arrange
            var input = "090123456"; // only 9 digits total

            // Act
            var result = PhoneNormalizer.TryNormalize(input, out var e164);

            // Assert
            Assert.False(result);
            Assert.Equal(string.Empty, e164);
        }

        [Fact]
        public void TryNormalize_NullOrWhiteSpace_ReturnsFalseAndEmptyE164()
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
        public void TryNormalize_NonDigitInput_ReturnsFalseAndEmptyE164()
        {
            // Arrange
            var input = "ABCDEF";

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
        public void FormatForDisplay_RawNineDigitInput_ReturnsFormattedString()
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
            var e164 = "12345";

            // Act
            var formatted = PhoneNormalizer.FormatForDisplay(e164);

            // Assert
            Assert.Equal(e164, formatted);
        }

        [Fact]
        public void FormatForDisplay_NonMatchingPatternButCorrectLength_ReturnsFormattedString()
        {
            // Arrange
            var e164 = "+84123456789"; // body "123456789" length 9, matches regex (starts with 1? actually regex requires 3,5,7,8,9, so this is invalid for TryNormalize but FormatForDisplay doesn't validate)

            // Act
            var formatted = PhoneNormalizer.FormatForDisplay(e164);

            // Assert
            Assert.Equal("0123.456.789", formatted);
        }
    }
}
