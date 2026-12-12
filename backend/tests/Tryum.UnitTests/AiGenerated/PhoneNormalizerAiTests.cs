using Xunit;
using Tryum.Application.Common;

namespace Tryum.UnitTests.AiGenerated
{
    public class PhoneNormalizerAiTests
    {
        // TryNormalize valid cases

        [Fact]
        public void TryNormalize_ValidLocalNumber_ReturnsTrueAndCorrectE164()
        {
            var input = "0901234567";
            var result = PhoneNormalizer.TryNormalize(input, out var e164);
            Assert.True(result);
            Assert.Equal("+84901234567", e164);
        }

        [Fact]
        public void TryNormalize_ValidInternationalWithPlus_ReturnsTrueAndCorrectE164()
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
        public void TryNormalize_ValidWith0084Prefix_ReturnsTrueAndCorrectE164()
        {
            var input = "0084 901 234 567";
            var result = PhoneNormalizer.TryNormalize(input, out var e164);
            Assert.True(result);
            Assert.Equal("+84901234567", e164);
        }

        // TryNormalize invalid cases

        [Fact]
        public void TryNormalize_NullOrWhiteSpace_ReturnsFalseAndEmptyE164()
        {
            var result1 = PhoneNormalizer.TryNormalize(null, out var e164a);
            var result2 = PhoneNormalizer.TryNormalize("   ", out var e164b);
            Assert.False(result1);
            Assert.False(result2);
            Assert.Equal(string.Empty, e164a);
            Assert.Equal(string.Empty, e164b);
        }

        [Fact]
        public void TryNormalize_NonDigitOnly_ReturnsFalse()
        {
            var result = PhoneNormalizer.TryNormalize("!!!", out var e164);
            Assert.False(result);
            Assert.Equal(string.Empty, e164);
        }

        [Fact]
        public void TryNormalize_WrongMobilePrefix_ReturnsFalse()
        {
            var input = "0123456789"; // after removing leading 0, body starts with 1 (invalid)
            var result = PhoneNormalizer.TryNormalize(input, out var e164);
            Assert.False(result);
            Assert.Equal(string.Empty, e164);
        }

        [Fact]
        public void TryNormalize_InvalidLength_ReturnsFalse()
        {
            var input = "084901234567"; // does not match any accepted pattern
            var result = PhoneNormalizer.TryNormalize(input, out var e164);
            Assert.False(result);
            Assert.Equal(string.Empty, e164);
        }

        // FormatForDisplay valid cases

        [Fact]
        public void FormatForDisplay_E164Input_ReturnsFormattedString()
        {
            var e164 = "+84901234567";
            var formatted = PhoneNormalizer.FormatForDisplay(e164);
            Assert.Equal("0901.234.567", formatted);
        }

        [Fact]
        public void FormatForDisplay_NonE164Input_ReturnsFormattedString()
        {
            var input = "901234567";
            var formatted = PhoneNormalizer.FormatForDisplay(input);
            Assert.Equal("0901.234.567", formatted);
        }

        // FormatForDisplay invalid case (wrong length)

        [Fact]
        public void FormatForDisplay_InvalidLength_ReturnsOriginalString()
        {
            var input = "+8412345"; // length after possible prefix is not 9
            var formatted = PhoneNormalizer.FormatForDisplay(input);
            Assert.Equal(input, formatted);
        }
    }
}
