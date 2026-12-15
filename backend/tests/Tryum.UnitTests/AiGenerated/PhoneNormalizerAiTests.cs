using Xunit;
using Tryum.Application.Common;

namespace Tryum.UnitTests.AiGenerated
{
    public class PhoneNormalizerAiTests
    {
        [Theory]
        [InlineData("0901234567", "+84901234567")]
        [InlineData("+84 901 234 567", "+84901234567")]
        [InlineData("84901234567", "+84901234567")]
        [InlineData("(090)123-4567", "+84901234567")]
        public void TryNormalize_ValidInputs_ReturnsTrueAndCorrectE164(string input, string expectedE164)
        {
            // Act
            var result = PhoneNormalizer.TryNormalize(input, out var e164);

            // Assert
            Assert.True(result);
            Assert.Equal(expectedE164, e164);
        }

        [Theory]
        [InlineData(null)]
        [InlineData("")]
        [InlineData("   ")]
        [InlineData("12345")]
        [InlineData("0123456789")]          // invalid mobile prefix
        [InlineData("+84 123 456 789")]    // invalid mobile prefix
        [InlineData("008912345678")]       // wrong country code
        [InlineData("090123456")]          // too short
        [InlineData("09012345678")]        // too long
        [InlineData("abcde!@#")]           // no digits
        public void TryNormalize_InvalidInputs_ReturnsFalseAndEmptyE164(string input)
        {
            // Act
            var result = PhoneNormalizer.TryNormalize(input, out var e164);

            // Assert
            Assert.False(result);
            Assert.Equal(string.Empty, e164);
        }

        [Theory]
        [InlineData("+84901234567", "0901.234.567")]
        [InlineData("901234567", "0901.234.567")]
        public void FormatForDisplay_ValidE164_ReturnsFormattedString(string e164, string expectedDisplay)
        {
            // Act
            var display = PhoneNormalizer.FormatForDisplay(e164);

            // Assert
            Assert.Equal(expectedDisplay, display);
        }

        [Theory]
        [InlineData("+841234567")]          // body length != 9
        [InlineData("12345")]               // too short
        [InlineData("+84abcdefg")]          // non‑digit characters, length != 9
        public void FormatForDisplay_InvalidLength_ReturnsOriginalString(string e164)
        {
            // Act
            var display = PhoneNormalizer.FormatForDisplay(e164);

            // Assert
            Assert.Equal(e164, display);
        }
    }
}
