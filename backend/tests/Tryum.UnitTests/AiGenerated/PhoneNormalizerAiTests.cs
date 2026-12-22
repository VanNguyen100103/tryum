using Xunit;
using Tryum.Application.Common;

namespace Tryum.UnitTests.AiGenerated
{
    public class PhoneNormalizerAiTests
    {
        [Fact]
        public void TryNormalize_ReturnsTrueAndCorrectE164_ForValidLocalNumber()
        {
            var input = "0901234567";
            var result = PhoneNormalizer.TryNormalize(input, out var e164);

            Assert.True(result);
            Assert.Equal("+84901234567", e164);
        }

        [Fact]
        public void TryNormalize_ReturnsTrueAndCorrectE164_ForValidInternationalNumberWithPlus()
        {
            var input = "+84 901 234 567";
            var result = PhoneNormalizer.TryNormalize(input, out var e164);

            Assert.True(result);
            Assert.Equal("+84901234567", e164);
        }

        [Fact]
        public void TryNormalize_ReturnsTrueAndCorrectE164_ForValidInternationalNumberWithoutPlus()
        {
            var input = "84901234567";
            var result = PhoneNormalizer.TryNormalize(input, out var e164);

            Assert.True(result);
            Assert.Equal("+84901234567", e164);
        }

        [Fact]
        public void TryNormalize_ReturnsTrueAndCorrectE164_ForValidNumberWith0084Prefix()
        {
            var input = "0084901234567";
            var result = PhoneNormalizer.TryNormalize(input, out var e164);

            Assert.True(result);
            Assert.Equal("+84901234567", e164);
        }

        [Fact]
        public void TryNormalize_ReturnsFalse_ForNullOrWhitespace()
        {
            var resultNull = PhoneNormalizer.TryNormalize(null, out var e164Null);
            var resultEmpty = PhoneNormalizer.TryNormalize(string.Empty, out var e164Empty);
            var resultSpace = PhoneNormalizer.TryNormalize("   ", out var e164Space);

            Assert.False(resultNull);
            Assert.False(resultEmpty);
            Assert.False(resultSpace);
            Assert.Equal(string.Empty, e164Null);
            Assert.Equal(string.Empty, e164Empty);
            Assert.Equal(string.Empty, e164Space);
        }

        [Fact]
        public void TryNormalize_ReturnsFalse_ForInvalidPrefix()
        {
            var input = "0123456789"; // prefix 1 after leading 0
            var result = PhoneNormalizer.TryNormalize(input, out var e164);

            Assert.False(result);
            Assert.Equal(string.Empty, e164);
        }

        [Fact]
        public void TryNormalize_ReturnsFalse_ForNonDigitInput()
        {
            var input = "ABCDEF";
            var result = PhoneNormalizer.TryNormalize(input, out var e164);

            Assert.False(result);
            Assert.Equal(string.Empty, e164);
        }

        [Fact]
        public void FormatForDisplay_ReturnsFormattedString_ForValidE164()
        {
            var e164 = "+84901234567";
            var formatted = PhoneNormalizer.FormatForDisplay(e164);

            Assert.Equal("0901.234.567", formatted);
        }

        [Fact]
        public void FormatForDisplay_ReturnsFormattedString_ForValidNumberWithoutPlus()
        {
            var e164 = "901234567";
            var formatted = PhoneNormalizer.FormatForDisplay(e164);

            Assert.Equal("0901.234.567", formatted);
        }

        [Fact]
        public void FormatForDisplay_ReturnsOriginal_WhenBodyLengthNotNine()
        {
            var shortInput = "+84123";
            var longInput = "+841234567890";

            var resultShort = PhoneNormalizer.FormatForDisplay(shortInput);
            var resultLong = PhoneNormalizer.FormatForDisplay(longInput);

            Assert.Equal(shortInput, resultShort);
            Assert.Equal(longInput, resultLong);
        }
    }
}
