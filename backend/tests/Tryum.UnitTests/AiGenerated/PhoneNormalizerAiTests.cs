using Xunit;
using Tryum.Application.Common;

namespace Tryum.UnitTests.AiGenerated
{
    public class PhoneNormalizerAiTests
    {
        [Fact]
        public void TryNormalize_ReturnsTrueAndNormalizedE164_ForStandardLocalNumber()
        {
            var input = "0901234567";
            var result = PhoneNormalizer.TryNormalize(input, out var e164);

            Assert.True(result);
            Assert.Equal("+84901234567", e164);
        }

        [Fact]
        public void TryNormalize_ReturnsTrueAndNormalizedE164_ForInternationalWithSpaces()
        {
            var input = "+84 901 234 567";
            var result = PhoneNormalizer.TryNormalize(input, out var e164);

            Assert.True(result);
            Assert.Equal("+84901234567", e164);
        }

        [Fact]
        public void TryNormalize_ReturnsTrueAndNormalizedE164_ForInternationalWithoutPlus()
        {
            var input = "84901234567";
            var result = PhoneNormalizer.TryNormalize(input, out var e164);

            Assert.True(result);
            Assert.Equal("+84901234567", e164);
        }

        [Fact]
        public void TryNormalize_ReturnsTrueAndNormalizedE164_ForInternationalWith0084Prefix()
        {
            var input = "0084901234567";
            var result = PhoneNormalizer.TryNormalize(input, out var e164);

            Assert.True(result);
            Assert.Equal("+84901234567", e164);
        }

        [Fact]
        public void TryNormalize_ReturnsTrueAndNormalizedE164_ForDifferentValidPrefix()
        {
            var input = "0912345678";
            var result = PhoneNormalizer.TryNormalize(input, out var e164);

            Assert.True(result);
            Assert.Equal("+84912345678", e164);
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
        public void TryNormalize_ReturnsFalse_ForNonNumericInput()
        {
            var result = PhoneNormalizer.TryNormalize("ABCDEF", out var e164);

            Assert.False(result);
            Assert.Equal(string.Empty, e164);
        }

        [Fact]
        public void TryNormalize_ReturnsFalse_ForInvalidPrefixAfterZero()
        {
            var result = PhoneNormalizer.TryNormalize("0123456789", out var e164);

            Assert.False(result);
            Assert.Equal(string.Empty, e164);
        }

        [Fact]
        public void TryNormalize_ReturnsFalse_ForInvalidInternationalPrefix()
        {
            var result = PhoneNormalizer.TryNormalize("+84 123 456 789", out var e164);

            Assert.False(result);
            Assert.Equal(string.Empty, e164);
        }

        [Fact]
        public void TryNormalize_ReturnsFalse_ForIncorrectLengthAfterCountryCode()
        {
            var result = PhoneNormalizer.TryNormalize("8491234567", out var e164);

            Assert.False(result);
            Assert.Equal(string.Empty, e164);
        }

        [Fact]
        public void FormatForDisplay_ReturnsFormattedString_WhenE164IsValid()
        {
            var e164 = "+84901234567";
            var formatted = PhoneNormalizer.FormatForDisplay(e164);

            Assert.Equal("0901.234.567", formatted);
        }

        [Fact]
        public void FormatForDisplay_ReturnsOriginal_WhenInputDoesNotStartWithPlus84()
        {
            var e164 = "84901234567";
            var formatted = PhoneNormalizer.FormatForDisplay(e164);

            Assert.Equal(e164, formatted);
        }

        [Fact]
        public void FormatForDisplay_FormatsAnyNineDigitBody()
        {
            var e164 = "+84123456789";
            var formatted = PhoneNormalizer.FormatForDisplay(e164);

            Assert.Equal("0123.456.789", formatted);
        }

        [Fact]
        public void FormatForDisplay_ReturnsOriginal_WhenBodyLengthIsNotNine()
        {
            var e164 = "+84123";
            var formatted = PhoneNormalizer.FormatForDisplay(e164);

            Assert.Equal(e164, formatted);
        }
    }
}
