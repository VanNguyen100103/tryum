using Xunit;
using Tryum.Application.Common;

namespace Tryum.UnitTests.AiGenerated
{
    public class PhoneNormalizerAiTests
    {
        [Fact]
        public void TryNormalize_ReturnsTrueAndNormalized_E164_ForStandardFormat()
        {
            var input = "0901234567";
            var result = PhoneNormalizer.TryNormalize(input, out var e164);
            Assert.True(result);
            Assert.Equal("+84901234567", e164);
        }

        [Fact]
        public void TryNormalize_AcceptsInternationalFormat_WithSpaces()
        {
            var input = "+84 901 234 567";
            var result = PhoneNormalizer.TryNormalize(input, out var e164);
            Assert.True(result);
            Assert.Equal("+84901234567", e164);
        }

        [Fact]
        public void TryNormalize_AcceptsPrefix84_NoPlus()
        {
            var input = "84901234567";
            var result = PhoneNormalizer.TryNormalize(input, out var e164);
            Assert.True(result);
            Assert.Equal("+84901234567", e164);
        }

        [Fact]
        public void TryNormalize_AcceptsPrefix0084()
        {
            var input = "0084901234567";
            var result = PhoneNormalizer.TryNormalize(input, out var e164);
            Assert.True(result);
            Assert.Equal("+84901234567", e164);
        }

        [Fact]
        public void TryNormalize_ReturnsFalse_ForNullOrEmpty()
        {
            Assert.False(PhoneNormalizer.TryNormalize(null, out var e1));
            Assert.False(PhoneNormalizer.TryNormalize(string.Empty, out var e2));
            Assert.False(PhoneNormalizer.TryNormalize("   ", out var e3));
        }

        [Fact]
        public void TryNormalize_ReturnsFalse_ForInvalidMobilePrefix()
        {
            var input = "0123456789"; // starts with 01, not a VN mobile prefix
            var result = PhoneNormalizer.TryNormalize(input, out var e164);
            Assert.False(result);
            Assert.Equal(string.Empty, e164);
        }

        [Fact]
        public void TryNormalize_ReturnsFalse_ForIncorrectLength()
        {
            var input = "09012345678"; // too many digits
            var result = PhoneNormalizer.TryNormalize(input, out var e164);
            Assert.False(result);
            Assert.Equal(string.Empty, e164);
        }

        [Fact]
        public void TryNormalize_ReturnsFalse_ForNonDigitCharactersOnly()
        {
            var input = "+84-ABC-DEF-GHI";
            var result = PhoneNormalizer.TryNormalize(input, out var e164);
            Assert.False(result);
            Assert.Equal(string.Empty, e164);
        }

        [Fact]
        public void FormatForDisplay_ConvertsNormalizedE164_ToDisplayFormat()
        {
            var e164 = "+84901234567";
            var display = PhoneNormalizer.FormatForDisplay(e164);
            Assert.Equal("0901.234.567", display);
        }

        [Fact]
        public void FormatForDisplay_ReturnsOriginal_WhenBodyLengthIsNotNine()
        {
            var e164 = "+841234567"; // only 8 digits after +84
            var result = PhoneNormalizer.FormatForDisplay(e164);
            Assert.Equal(e164, result);
        }

        [Fact]
        public void FormatForDisplay_HandlesNonPrefixedNineDigitString()
        {
            var input = "901234567";
            var result = PhoneNormalizer.FormatForDisplay(input);
            Assert.Equal("0901.234.567", result);
        }
    }
}
