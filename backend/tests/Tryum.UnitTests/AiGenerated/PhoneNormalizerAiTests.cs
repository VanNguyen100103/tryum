using Xunit;
using Tryum.Application.Common;

namespace Tryum.UnitTests.AiGenerated
{
    public class PhoneNormalizerAiTests
    {
        [Fact]
        public void TryNormalize_ValidLocalNumber_ReturnsTrueAndNormalized()
        {
            var input = "0901234567";
            var result = PhoneNormalizer.TryNormalize(input, out var e164);
            Assert.True(result);
            Assert.Equal("+84901234567", e164);
        }

        [Fact]
        public void TryNormalize_ValidInternationalWithSpaces_ReturnsTrueAndNormalized()
        {
            var input = "+84 901 234 567";
            var result = PhoneNormalizer.TryNormalize(input, out var e164);
            Assert.True(result);
            Assert.Equal("+84901234567", e164);
        }

        [Fact]
        public void TryNormalize_ValidInternationalWithoutPlus_ReturnsTrueAndNormalized()
        {
            var input = "84901234567";
            var result = PhoneNormalizer.TryNormalize(input, out var e164);
            Assert.True(result);
            Assert.Equal("+84901234567", e164);
        }

        [Fact]
        public void TryNormalize_ValidInternationalWith0084Prefix_ReturnsTrueAndNormalized()
        {
            var input = "0084901234567";
            var result = PhoneNormalizer.TryNormalize(input, out var e164);
            Assert.True(result);
            Assert.Equal("+84901234567", e164);
        }

        [Fact]
        public void TryNormalize_NullInput_ReturnsFalseAndEmptyE164()
        {
            string? input = null;
            var result = PhoneNormalizer.TryNormalize(input, out var e164);
            Assert.False(result);
            Assert.Equal(string.Empty, e164);
        }

        [Fact]
        public void TryNormalize_EmptyString_ReturnsFalseAndEmptyE164()
        {
            var input = "";
            var result = PhoneNormalizer.TryNormalize(input, out var e164);
            Assert.False(result);
            Assert.Equal(string.Empty, e164);
        }

        [Fact]
        public void TryNormalize_WhitespaceInput_ReturnsFalseAndEmptyE164()
        {
            var input = "   ";
            var result = PhoneNormalizer.TryNormalize(input, out var e164);
            Assert.False(result);
            Assert.Equal(string.Empty, e164);
        }

        [Fact]
        public void TryNormalize_InvalidPrefix_ReturnsFalse()
        {
            var input = "0123456789"; // prefix 1 is not a VN mobile prefix
            var result = PhoneNormalizer.TryNormalize(input, out var e164);
            Assert.False(result);
            Assert.Equal(string.Empty, e164);
        }

        [Fact]
        public void TryNormalize_IncorrectLength_ReturnsFalse()
        {
            var input = "090123456"; // only 9 digits
            var result = PhoneNormalizer.TryNormalize(input, out var e164);
            Assert.False(result);
            Assert.Equal(string.Empty, e164);
        }

        [Fact]
        public void TryNormalize_NonDigitCharactersOnly_ReturnsFalse()
        {
            var input = "+84-ABC-DEF-GHI";
            var result = PhoneNormalizer.TryNormalize(input, out var e164);
            Assert.False(result);
            Assert.Equal(string.Empty, e164);
        }

        [Fact]
        public void FormatForDisplay_ValidE164_ReturnsFormattedString()
        {
            var e164 = "+84901234567";
            var formatted = PhoneNormalizer.FormatForDisplay(e164);
            Assert.Equal("0901.234.567", formatted);
        }

        [Fact]
        public void FormatForDisplay_E164WithoutPlus_ReturnsFormattedString()
        {
            var e164 = "84901234567";
            var formatted = PhoneNormalizer.FormatForDisplay(e164);
            // Body will be the full string (since it doesn't start with +84) and length is 11, so it returns the original input
            Assert.Equal(e164, formatted);
        }

        [Fact]
        public void FormatForDisplay_NonE164ShortString_ReturnsInputUnchanged()
        {
            var input = "12345";
            var formatted = PhoneNormalizer.FormatForDisplay(input);
            Assert.Equal(input, formatted);
        }

        [Fact]
        public void FormatForDisplay_NullOrEmpty_ReturnsInputUnchanged()
        {
            var input = "";
            var formatted = PhoneNormalizer.FormatForDisplay(input);
            Assert.Equal(input, formatted);
        }
    }
}
