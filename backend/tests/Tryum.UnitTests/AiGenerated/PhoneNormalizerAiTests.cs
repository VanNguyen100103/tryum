using Xunit;
using Tryum.Application.Common;

namespace Tryum.UnitTests.AiGenerated
{
    public class PhoneNormalizerAiTests
    {
        [Fact]
        public void TryNormalize_ValidLocalNumber_ReturnsTrueAndCorrectE164()
        {
            var input = "0901234567";
            var result = PhoneNormalizer.TryNormalize(input, out var e164);
            Assert.True(result);
            Assert.Equal("+84901234567", e164);
        }

        [Fact]
        public void TryNormalize_ValidInternationalWithSpaces_ReturnsTrueAndCorrectE164()
        {
            var input = "+84 901 234 567";
            var result = PhoneNormalizer.TryNormalize(input, out var e164);
            Assert.True(result);
            Assert.Equal("+84901234567", e164);
        }

        [Fact]
        public void TryNormalize_ValidInternationalWithoutPlus_ReturnsTrueAndCorrectE164()
        {
            var input = "84901234567";
            var result = PhoneNormalizer.TryNormalize(input, out var e164);
            Assert.True(result);
            Assert.Equal("+84901234567", e164);
        }

        [Fact]
        public void TryNormalize_InvalidPrefix_ReturnsFalseAndEmptyE164()
        {
            var input = "0123456789";
            var result = PhoneNormalizer.TryNormalize(input, out var e164);
            Assert.False(result);
            Assert.Equal(string.Empty, e164);
        }

        [Fact]
        public void TryNormalize_NullOrWhitespace_ReturnsFalseAndEmptyE164()
        {
            var resultNull = PhoneNormalizer.TryNormalize(null, out var e164Null);
            var resultWhite = PhoneNormalizer.TryNormalize("   ", out var e164White);
            Assert.False(resultNull);
            Assert.False(resultWhite);
            Assert.Equal(string.Empty, e164Null);
            Assert.Equal(string.Empty, e164White);
        }

        [Fact]
        public void TryNormalize_NonDigitCharactersOnly_ReturnsFalseAndEmptyE164()
        {
            var input = "+++---";
            var result = PhoneNormalizer.TryNormalize(input, out var e164);
            Assert.False(result);
            Assert.Equal(string.Empty, e164);
        }

        [Fact]
        public void TryNormalize_TooShortDigits_ReturnsFalseAndEmptyE164()
        {
            var input = "09012345";
            var result = PhoneNormalizer.TryNormalize(input, out var e164);
            Assert.False(result);
            Assert.Equal(string.Empty, e164);
        }

        [Fact]
        public void FormatForDisplay_ValidE164_ReturnsFormattedString()
        {
            var input = "+84901234567";
            var formatted = PhoneNormalizer.FormatForDisplay(input);
            Assert.Equal("0901.234.567", formatted);
        }

        [Fact]
        public void FormatForDisplay_ValidWithoutPlus_ReturnsFormattedString()
        {
            var input = "901234567";
            var formatted = PhoneNormalizer.FormatForDisplay(input);
            Assert.Equal("0901.234.567", formatted);
        }

        [Fact]
        public void FormatForDisplay_InvalidLength_ReturnsInputUnchanged()
        {
            var input = "+841234567";
            var formatted = PhoneNormalizer.FormatForDisplay(input);
            Assert.Equal(input, formatted);
        }

        [Fact]
        public void FormatForDisplay_EmptyString_ReturnsEmptyString()
        {
            var input = "";
            var formatted = PhoneNormalizer.FormatForDisplay(input);
            Assert.Equal(input, formatted);
        }

        [Fact]
        public void FormatForDisplay_NonStandardDigits_ReturnsFormattedString()
        {
            var input = "123456789";
            var formatted = PhoneNormalizer.FormatForDisplay(input);
            Assert.Equal("0123.456.789", formatted);
        }
    }
}
