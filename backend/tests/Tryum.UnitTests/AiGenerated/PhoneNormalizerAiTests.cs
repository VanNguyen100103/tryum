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
        public void TryNormalize_ReturnsTrueAndCorrectE164_ForNumberWithSpacesAndPlus()
        {
            var input = "+84 901 234 567";
            var result = PhoneNormalizer.TryNormalize(input, out var e164);

            Assert.True(result);
            Assert.Equal("+84901234567", e164);
        }

        [Fact]
        public void TryNormalize_ReturnsTrueAndCorrectE164_ForNumberStartingWith84()
        {
            var input = "84901234567";
            var result = PhoneNormalizer.TryNormalize(input, out var e164);

            Assert.True(result);
            Assert.Equal("+84901234567", e164);
        }

        [Fact]
        public void TryNormalize_ReturnsTrueAndCorrectE164_ForNumberStartingWith0084()
        {
            var input = "0084901234567";
            var result = PhoneNormalizer.TryNormalize(input, out var e164);

            Assert.True(result);
            Assert.Equal("+84901234567", e164);
        }

        [Fact]
        public void TryNormalize_ReturnsFalse_ForNullOrEmptyInput()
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
        public void TryNormalize_ReturnsFalse_ForNonDigitCharactersOnly()
        {
            var result = PhoneNormalizer.TryNormalize("abc-def", out var e164);

            Assert.False(result);
            Assert.Equal(string.Empty, e164);
        }

        [Fact]
        public void TryNormalize_ReturnsFalse_ForInvalidPrefix()
        {
            var input = "+84 123 456 789";
            var result = PhoneNormalizer.TryNormalize(input, out var e164);

            Assert.False(result);
            Assert.Equal(string.Empty, e164);
        }

        [Fact]
        public void TryNormalize_ReturnsFalse_ForIncorrectLength()
        {
            var input = "8490123456"; // only 10 digits total, not matching any rule
            var result = PhoneNormalizer.TryNormalize(input, out var e164);

            Assert.False(result);
            Assert.Equal(string.Empty, e164);
        }

        [Fact]
        public void TryNormalize_ReturnsFalse_ForZeroPrefixNotFollowedByValidMobilePrefix()
        {
            var input = "0123456789"; // after removing leading 0, body starts with 1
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
        public void FormatForDisplay_ReturnsOriginal_WhenBodyLengthIsNotNine()
        {
            var e164 = "84901234567"; // body length is 11, not 9
            var formatted = PhoneNormalizer.FormatForDisplay(e164);

            Assert.Equal(e164, formatted);
        }

        [Fact]
        public void FormatForDisplay_FormatsArbitraryNineDigitBody()
        {
            var e164 = "+84123456789";
            var formatted = PhoneNormalizer.FormatForDisplay(e164);

            Assert.Equal("0123.456.789", formatted);
        }

        [Fact]
        public void FormatForDisplay_ReturnsOriginal_WhenInputIsTooShort()
        {
            var e164 = "+84";
            var formatted = PhoneNormalizer.FormatForDisplay(e164);

            Assert.Equal(e164, formatted);
        }
    }
}
