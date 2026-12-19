using Xunit;
using Tryum.Application.Common;

namespace Tryum.UnitTests.AiGenerated
{
    public class PhoneNormalizerAiTests
    {
        [Fact]
        public void TryNormalize_ValidLocalNumber_ReturnsTrueAndNormalizedE164()
        {
            var input = "0901234567";
            var result = PhoneNormalizer.TryNormalize(input, out var e164);
            Assert.True(result);
            Assert.Equal("+84901234567", e164);
        }

        [Fact]
        public void TryNormalize_ValidInternationalWithSpaces_ReturnsTrueAndNormalizedE164()
        {
            var input = "+84 901 234 567";
            var result = PhoneNormalizer.TryNormalize(input, out var e164);
            Assert.True(result);
            Assert.Equal("+84901234567", e164);
        }

        [Fact]
        public void TryNormalize_ValidInternationalWithoutPlus_ReturnsTrueAndNormalizedE164()
        {
            var input = "84901234567";
            var result = PhoneNormalizer.TryNormalize(input, out var e164);
            Assert.True(result);
            Assert.Equal("+84901234567", e164);
        }

        [Fact]
        public void TryNormalize_ValidInternationalWith0084Prefix_ReturnsTrueAndNormalizedE164()
        {
            var input = "0084901234567";
            var result = PhoneNormalizer.TryNormalize(input, out var e164);
            Assert.True(result);
            Assert.Equal("+84901234567", e164);
        }

        [Fact]
        public void TryNormalize_InvalidNullInput_ReturnsFalse()
        {
            var result = PhoneNormalizer.TryNormalize(null, out var e164);
            Assert.False(result);
            Assert.Equal(string.Empty, e164);
        }

        [Fact]
        public void TryNormalize_InvalidEmptyString_ReturnsFalse()
        {
            var result = PhoneNormalizer.TryNormalize(string.Empty, out var e164);
            Assert.False(result);
            Assert.Equal(string.Empty, e164);
        }

        [Fact]
        public void TryNormalize_InvalidWhitespace_ReturnsFalse()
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
        public void TryNormalize_InvalidLength_ReturnsFalse()
        {
            var result = PhoneNormalizer.TryNormalize("8490123456", out var e164);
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
        public void FormatForDisplay_ValidWithoutPlus_ReturnsFormattedString()
        {
            var e164 = "901234567";
            var formatted = PhoneNormalizer.FormatForDisplay(e164);
            Assert.Equal("0901.234.567", formatted);
        }

        [Fact]
        public void FormatForDisplay_InvalidLength_ReturnsOriginal()
        {
            var e164 = "12345";
            var formatted = PhoneNormalizer.FormatForDisplay(e164);
            Assert.Equal(e164, formatted);
        }

        [Fact]
        public void FormatForDisplay_NullInput_ThrowsNullReferenceException()
        {
            Assert.Throws<NullReferenceException>(() => PhoneNormalizer.FormatForDisplay(null!));
        }
    }
}
