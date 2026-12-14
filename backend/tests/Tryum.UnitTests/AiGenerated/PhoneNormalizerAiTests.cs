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
        public void TryNormalize_NullOrEmptyInput_ReturnsFalse()
        {
            var result1 = PhoneNormalizer.TryNormalize(null, out var e164_1);
            var result2 = PhoneNormalizer.TryNormalize(string.Empty, out var e164_2);
            var result3 = PhoneNormalizer.TryNormalize("   ", out var e164_3);

            Assert.False(result1);
            Assert.False(result2);
            Assert.False(result3);
            Assert.Equal(string.Empty, e164_1);
            Assert.Equal(string.Empty, e164_2);
            Assert.Equal(string.Empty, e164_3);
        }

        [Fact]
        public void TryNormalize_InvalidPrefix_ReturnsFalse()
        {
            var input = "0123456789"; // starts with 0 but prefix 1 is not a VN mobile prefix
            var result = PhoneNormalizer.TryNormalize(input, out var e164);
            Assert.False(result);
            Assert.Equal(string.Empty, e164);
        }

        [Fact]
        public void TryNormalize_WrongLength_ReturnsFalse()
        {
            var inputShort = "090123456"; // 9 digits total
            var inputLong = "09012345678"; // 11 digits total
            var resultShort = PhoneNormalizer.TryNormalize(inputShort, out var e164Short);
            var resultLong = PhoneNormalizer.TryNormalize(inputLong, out var e164Long);

            Assert.False(resultShort);
            Assert.False(resultLong);
            Assert.Equal(string.Empty, e164Short);
            Assert.Equal(string.Empty, e164Long);
        }

        [Fact]
        public void TryNormalize_NonDigitCharactersAreIgnoredButResultMayBeInvalid()
        {
            var input = "09012a34567";
            var result = PhoneNormalizer.TryNormalize(input, out var e164);
            // After removing non‑digit characters we get 0901234567 which is valid
            Assert.True(result);
            Assert.Equal("+84901234567", e164);
        }

        [Fact]
        public void FormatForDisplay_ValidE164_ReturnsFormattedString()
        {
            var e164 = "+84901234567";
            var formatted = PhoneNormalizer.FormatForDisplay(e164);
            Assert.Equal("0901.234.567", formatted);
        }

        [Fact]
        public void FormatForDisplay_InputWithoutPlus84_ReturnsOriginalWhenLengthNot9()
        {
            var input = "84901234567"; // length 11, not 9 after stripping
            var formatted = PhoneNormalizer.FormatForDisplay(input);
            Assert.Equal(input, formatted);
        }

        [Fact]
        public void FormatForDisplay_NonStandardBodyStillFormats()
        {
            var e164 = "+84123456789";
            var formatted = PhoneNormalizer.FormatForDisplay(e164);
            Assert.Equal("0123.456.789", formatted);
        }
    }
}
