using Xunit;
using Tryum.Application.Common;

namespace Tryum.UnitTests.AiGenerated
{
    public class PhoneNormalizerAiTests
    {
        [Fact]
        public void TryNormalize_ReturnsTrueAndNormalizedE164_ForStandardVietnamMobileNumber()
        {
            var input = "0901234567";
            var result = PhoneNormalizer.TryNormalize(input, out var e164);

            Assert.True(result);
            Assert.Equal("+84901234567", e164);
        }

        [Fact]
        public void TryNormalize_ReturnsTrueAndNormalizedE164_ForNumberWithPlusAndSpaces()
        {
            var input = "+84 901 234 567";
            var result = PhoneNormalizer.TryNormalize(input, out var e164);

            Assert.True(result);
            Assert.Equal("+84901234567", e164);
        }

        [Fact]
        public void TryNormalize_ReturnsTrueAndNormalizedE164_ForNumberWith0084Prefix()
        {
            var input = "0084 901 234 567";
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
            var result = PhoneNormalizer.TryNormalize("abc", out var e164);

            Assert.False(result);
            Assert.Equal(string.Empty, e164);
        }

        [Fact]
        public void TryNormalize_ReturnsFalse_ForInvalidPrefix()
        {
            var result = PhoneNormalizer.TryNormalize("0123456789", out var e164);

            Assert.False(result);
            Assert.Equal(string.Empty, e164);
        }

        [Fact]
        public void TryNormalize_ReturnsFalse_ForIncorrectLength()
        {
            var result = PhoneNormalizer.TryNormalize("090123456", out var e164); // 9 digits

            Assert.False(result);
            Assert.Equal(string.Empty, e164);
        }

        [Fact]
        public void TryNormalize_ReturnsFalse_ForNonMobilePrefix()
        {
            var result = PhoneNormalizer.TryNormalize("0601234567", out var e164); // body starts with 6

            Assert.False(result);
            Assert.Equal(string.Empty, e164);
        }

        [Fact]
        public void TryNormalize_ReturnsFalse_ForExtraDigitsBeyondValidPattern()
        {
            var result = PhoneNormalizer.TryNormalize("09012345678", out var e164); // 11 digits starting with 0

            Assert.False(result);
            Assert.Equal(string.Empty, e164);
        }

        [Fact]
        public void FormatForDisplay_ReturnsFormattedString_ForE164Input()
        {
            var input = "+84901234567";
            var formatted = PhoneNormalizer.FormatForDisplay(input);

            Assert.Equal("0901.234.567", formatted);
        }

        [Fact]
        public void FormatForDisplay_ReturnsFormattedString_ForPlainBodyInput()
        {
            var input = "901234567";
            var formatted = PhoneNormalizer.FormatForDisplay(input);

            Assert.Equal("0901.234.567", formatted);
        }

        [Fact]
        public void FormatForDisplay_ReturnsOriginalString_WhenLengthIsNotNine()
        {
            var input = "+8412345";
            var formatted = PhoneNormalizer.FormatForDisplay(input);

            Assert.Equal(input, formatted);
        }
    }
}
