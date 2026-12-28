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
        public void TryNormalize_NullInput_ReturnsFalse()
        {
            var result = PhoneNormalizer.TryNormalize(null, out var e164);
            Assert.False(result);
            Assert.Equal(string.Empty, e164);
        }

        [Fact]
        public void TryNormalize_EmptyString_ReturnsFalse()
        {
            var result = PhoneNormalizer.TryNormalize(string.Empty, out var e164);
            Assert.False(result);
            Assert.Equal(string.Empty, e164);
        }

        [Fact]
        public void TryNormalize_WhitespaceInput_ReturnsFalse()
        {
            var result = PhoneNormalizer.TryNormalize("   ", out var e164);
            Assert.False(result);
            Assert.Equal(string.Empty, e164);
        }

        [Fact]
        public void TryNormalize_InvalidPrefix_ReturnsFalse()
        {
            var result = PhoneNormalizer.TryNormalize("0123456789", out var e164);
            Assert.False(result);
            Assert.Equal(string.Empty, e164);
        }

        [Fact]
        public void TryNormalize_WrongLength_ReturnsFalse()
        {
            var result = PhoneNormalizer.TryNormalize("090123456", out var e164); // 9 digits only
            Assert.False(result);
            Assert.Equal(string.Empty, e164);
        }

        [Fact]
        public void TryNormalize_TooLongNumber_ReturnsFalse()
        {
            var result = PhoneNormalizer.TryNormalize("09012345678", out var e164); // 11 digits starting with 0
            Assert.False(result);
            Assert.Equal(string.Empty, e164);
        }

        [Fact]
        public void TryNormalize_NonDigitCharactersOnly_ReturnsFalse()
        {
            var result = PhoneNormalizer.TryNormalize("+++---", out var e164);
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
        public void FormatForDisplay_E164WithoutPlus_ReturnsOriginal()
        {
            var e164 = "84901234567";
            var formatted = PhoneNormalizer.FormatForDisplay(e164);
            Assert.Equal(e164, formatted);
        }

        [Fact]
        public void FormatForDisplay_InvalidLength_ReturnsOriginal()
        {
            var e164 = "+84123";
            var formatted = PhoneNormalizer.FormatForDisplay(e164);
            Assert.Equal(e164, formatted);
        }
    }
}
