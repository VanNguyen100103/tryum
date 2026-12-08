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
            var input = "84 901 234 567";
            var result = PhoneNormalizer.TryNormalize(input, out var e164);
            Assert.True(result);
            Assert.Equal("+84901234567", e164);
        }

        [Fact]
        public void TryNormalize_ValidWithCountryCode0084_ReturnsTrueAndNormalized()
        {
            var input = "0084 901 234 567";
            var result = PhoneNormalizer.TryNormalize(input, out var e164);
            Assert.True(result);
            Assert.Equal("+84901234567", e164);
        }

        [Fact]
        public void TryNormalize_NullOrEmptyInput_ReturnsFalse()
        {
            Assert.False(PhoneNormalizer.TryNormalize(null, out var e164Null));
            Assert.Equal(string.Empty, e164Null);

            Assert.False(PhoneNormalizer.TryNormalize(string.Empty, out var e164Empty));
            Assert.Equal(string.Empty, e164Empty);

            Assert.False(PhoneNormalizer.TryNormalize("   ", out var e164White));
            Assert.Equal(string.Empty, e164White);
        }

        [Fact]
        public void TryNormalize_InvalidPrefix_ReturnsFalse()
        {
            var input = "0123456789";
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
            var display = PhoneNormalizer.FormatForDisplay(e164);
            Assert.Equal("0901.234.567", display);
        }

        [Fact]
        public void FormatForDisplay_NonE164Input_ReturnsOriginal()
        {
            var input = "84901234567";
            var display = PhoneNormalizer.FormatForDisplay(input);
            Assert.Equal(input, display);
        }

        [Fact]
        public void FormatForDisplay_InvalidLength_ReturnsOriginal()
        {
            var input = "123";
            var display = PhoneNormalizer.FormatForDisplay(input);
            Assert.Equal(input, display);
        }
    }
}
