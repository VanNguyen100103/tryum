using Xunit;
using Tryum.Application.Common;

namespace Tryum.UnitTests.AiGenerated
{
    public class PhoneNormalizerAiTests
    {
        [Fact]
        public void TryNormalize_ReturnsTrueAndCorrectE164_ForPlainVietnameseNumber()
        {
            var input = "0901234567";
            var result = PhoneNormalizer.TryNormalize(input, out var e164);
            Assert.True(result);
            Assert.Equal("+84901234567", e164);
        }

        [Fact]
        public void TryNormalize_ReturnsTrueAndCorrectE164_ForNumberWithCountryCodeAndSpaces()
        {
            var input = "+84 901 234 567";
            var result = PhoneNormalizer.TryNormalize(input, out var e164);
            Assert.True(result);
            Assert.Equal("+84901234567", e164);
        }

        [Fact]
        public void TryNormalize_ReturnsTrueAndCorrectE164_ForNumberWithCountryCodeNoPlus()
        {
            var input = "84901234567";
            var result = PhoneNormalizer.TryNormalize(input, out var e164);
            Assert.True(result);
            Assert.Equal("+84901234567", e164);
        }

        [Fact]
        public void TryNormalize_ReturnsTrueAndCorrectE164_ForNumberWithInternationalPrefix0084()
        {
            var input = "0084901234567";
            var result = PhoneNormalizer.TryNormalize(input, out var e164);
            Assert.True(result);
            Assert.Equal("+84901234567", e164);
        }

        [Fact]
        public void TryNormalize_ReturnsFalse_ForNullInput()
        {
            var result = PhoneNormalizer.TryNormalize(null, out var e164);
            Assert.False(result);
            Assert.Equal(string.Empty, e164);
        }

        [Fact]
        public void TryNormalize_ReturnsFalse_ForEmptyString()
        {
            var result = PhoneNormalizer.TryNormalize(string.Empty, out var e164);
            Assert.False(result);
            Assert.Equal(string.Empty, e164);
        }

        [Fact]
        public void TryNormalize_ReturnsFalse_ForWhitespaceOnly()
        {
            var result = PhoneNormalizer.TryNormalize("   ", out var e164);
            Assert.False(result);
            Assert.Equal(string.Empty, e164);
        }

        [Fact]
        public void TryNormalize_ReturnsFalse_ForNonDigitCharactersOnly()
        {
            var result = PhoneNormalizer.TryNormalize("+++---", out var e164);
            Assert.False(result);
            Assert.Equal(string.Empty, e164);
        }

        [Fact]
        public void TryNormalize_ReturnsFalse_ForInvalidMobilePrefix()
        {
            var input = "0123456789"; // prefix 1 is not allowed
            var result = PhoneNormalizer.TryNormalize(input, out var e164);
            Assert.False(result);
            Assert.Equal(string.Empty, e164);
        }

        [Fact]
        public void TryNormalize_ReturnsFalse_ForIncorrectLengthAfterCleaning()
        {
            var input = "090123456"; // only 9 digits total
            var result = PhoneNormalizer.TryNormalize(input, out var e164);
            Assert.False(result);
            Assert.Equal(string.Empty, e164);
        }

        [Fact]
        public void TryNormalize_ReturnsFalse_ForExtraDigitsBeyondExpected()
        {
            var input = "09012345678"; // 11 digits starting with 0, not a valid pattern
            var result = PhoneNormalizer.TryNormalize(input, out var e164);
            Assert.False(result);
            Assert.Equal(string.Empty, e164);
        }

        [Fact]
        public void FormatForDisplay_ReturnsFormattedString_ForE164Input()
        {
            var e164 = "+84901234567";
            var formatted = PhoneNormalizer.FormatForDisplay(e164);
            Assert.Equal("0901.234.567", formatted);
        }

        [Fact]
        public void FormatForDisplay_ReturnsFormattedString_ForPlainNineDigitInput()
        {
            var e164 = "901234567";
            var formatted = PhoneNormalizer.FormatForDisplay(e164);
            Assert.Equal("0901.234.567", formatted);
        }

        [Fact]
        public void FormatForDisplay_ReturnsOriginal_WhenBodyLengthIsNotNine()
        {
            var e164 = "+841234567"; // body length 8
            var formatted = PhoneNormalizer.FormatForDisplay(e164);
            Assert.Equal(e164, formatted);
        }

        [Fact]
        public void FormatForDisplay_ReturnsOriginal_WhenInputIsEmpty()
        {
            var e164 = string.Empty;
            var formatted = PhoneNormalizer.FormatForDisplay(e164);
            Assert.Equal(e164, formatted);
        }

        [Fact]
        public void FormatForDisplay_ReturnsOriginal_WhenInputDoesNotStartWithPlus84AndLengthIsNotNine()
        {
            var e164 = "12345678"; // length 8
            var formatted = PhoneNormalizer.FormatForDisplay(e164);
            Assert.Equal(e164, formatted);
        }
    }
}
