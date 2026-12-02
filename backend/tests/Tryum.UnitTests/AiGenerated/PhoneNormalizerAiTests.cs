using Xunit;
using Tryum.Application.Common;

namespace Tryum.UnitTests.AiGenerated
{
    public class PhoneNormalizerAiTests
    {
        [Fact]
        public void TryNormalize_ValidLocalNumber_ReturnsTrueAndNormalized()
        {
            // Arrange
            string input = "0901234567";

            // Act
            bool result = PhoneNormalizer.TryNormalize(input, out string e164);

            // Assert
            Assert.True(result);
            Assert.Equal("+84901234567", e164);
        }

        [Fact]
        public void TryNormalize_ValidInternationalWithSpaces_ReturnsTrueAndNormalized()
        {
            // Arrange
            string input = "+84 901 234 567";

            // Act
            bool result = PhoneNormalizer.TryNormalize(input, out string e164);

            // Assert
            Assert.True(result);
            Assert.Equal("+84901234567", e164);
        }

        [Fact]
        public void TryNormalize_ValidInternationalWithoutPlus_ReturnsTrueAndNormalized()
        {
            // Arrange
            string input = "84901234567";

            // Act
            bool result = PhoneNormalizer.TryNormalize(input, out string e164);

            // Assert
            Assert.True(result);
            Assert.Equal("+84901234567", e164);
        }

        [Fact]
        public void TryNormalize_ValidInternationalWith0084Prefix_ReturnsTrueAndNormalized()
        {
            // Arrange
            string input = "0084901234567";

            // Act
            bool result = PhoneNormalizer.TryNormalize(input, out string e164);

            // Assert
            Assert.True(result);
            Assert.Equal("+84901234567", e164);
        }

        [Fact]
        public void TryNormalize_NullOrEmptyInput_ReturnsFalse()
        {
            // Arrange
            string? input = null;

            // Act
            bool resultNull = PhoneNormalizer.TryNormalize(input, out string e164Null);
            bool resultEmpty = PhoneNormalizer.TryNormalize(string.Empty, out string e164Empty);
            bool resultWhiteSpace = PhoneNormalizer.TryNormalize("   ", out string e164WhiteSpace);

            // Assert
            Assert.False(resultNull);
            Assert.False(resultEmpty);
            Assert.False(resultWhiteSpace);
            Assert.Equal(string.Empty, e164Null);
            Assert.Equal(string.Empty, e164Empty);
            Assert.Equal(string.Empty, e164WhiteSpace);
        }

        [Fact]
        public void TryNormalize_InvalidPrefix_ReturnsFalse()
        {
            // Arrange
            string input = "0123456789"; // Prefix 1 is not a VN mobile prefix

            // Act
            bool result = PhoneNormalizer.TryNormalize(input, out string e164);

            // Assert
            Assert.False(result);
            Assert.Equal(string.Empty, e164);
        }

        [Fact]
        public void TryNormalize_IncorrectLength_ReturnsFalse()
        {
            // Arrange
            string shortInput = "090123456";   // 9 digits total
            string longInput = "09012345678"; // 11 digits total

            // Act
            bool resultShort = PhoneNormalizer.TryNormalize(shortInput, out string e164Short);
            bool resultLong = PhoneNormalizer.TryNormalize(longInput, out string e164Long);

            // Assert
            Assert.False(resultShort);
            Assert.False(resultLong);
            Assert.Equal(string.Empty, e164Short);
            Assert.Equal(string.Empty, e164Long);
        }

        [Fact]
        public void FormatForDisplay_ValidE164_ReturnsFormattedString()
        {
            // Arrange
            string e164 = "+84901234567";

            // Act
            string formatted = PhoneNormalizer.FormatForDisplay(e164);

            // Assert
            Assert.Equal("0901.234.567", formatted);
        }

        [Fact]
        public void FormatForDisplay_InputWithoutPlusPrefix_ReturnsOriginal()
        {
            // Arrange
            string input = "84901234567";

            // Act
            string result = PhoneNormalizer.FormatForDisplay(input);

            // Assert
            Assert.Equal(input, result);
        }

        [Fact]
        public void FormatForDisplay_InvalidLength_ReturnsOriginal()
        {
            // Arrange
            string input = "123";

            // Act
            string result = PhoneNormalizer.FormatForDisplay(input);

            // Assert
            Assert.Equal(input, result);
        }
    }
}
