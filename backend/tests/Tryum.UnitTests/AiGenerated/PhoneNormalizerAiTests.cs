using Xunit;
using Tryum.Application.Common;

namespace Tryum.UnitTests.AiGenerated
{
    public class PhoneNormalizerAiTests
    {
        [Fact]
        public void TryNormalize_ReturnsFalse_WhenInputIsNull()
        {
            var result = PhoneNormalizer.TryNormalize(null, out var e164);
            Assert.False(result);
            Assert.Equal(string.Empty, e164);
        }

        [Fact]
        public void TryNormalize_ReturnsFalse_WhenInputIsWhiteSpace()
        {
            var result = PhoneNormalizer.TryNormalize("   ", out var e164);
            Assert.False(result);
            Assert.Equal(string.Empty, e164);
        }

        [Fact]
        public void TryNormalize_ReturnsFalse_WhenNoDigitsPresent()
        {
            var result = PhoneNormalizer.TryNormalize("abc-def", out var e164);
            Assert.False(result);
            Assert.Equal(string.Empty, e164);
        }

        [Fact]
        public void TryNormalize_ReturnsTrue_AndNormalizesStandardFormat()
        {
            var result = PhoneNormalizer.TryNormalize("0901234567", out var e164);
            Assert.True(result);
            Assert.Equal("+84901234567", e164);
        }

        [Fact]
        public void TryNormalize_ReturnsTrue_AndNormalizesWithPlus84AndSpaces()
        {
            var result = PhoneNormalizer.TryNormalize("+84 901 234 567", out var e164);
            Assert.True(result);
            Assert.Equal("+84901234567", e164);
        }

        [Fact]
        public void TryNormalize_ReturnsTrue_AndNormalizesWithoutPlus()
        {
            var result = PhoneNormalizer.TryNormalize("84901234567", out var e164);
            Assert.True(result);
            Assert.Equal("+84901234567", e164);
        }

        [Fact]
        public void TryNormalize_ReturnsTrue_AndNormalizesWith0084Prefix()
        {
            var result = PhoneNormalizer.TryNormalize("0084901234567", out var e164);
            Assert.True(result);
            Assert.Equal("+84901234567", e164);
        }

        [Fact]
        public void TryNormalize_ReturnsFalse_WhenPrefixIsInvalid()
        {
            var result = PhoneNormalizer.TryNormalize("0601234567", out var e164);
            Assert.False(result);
            Assert.Equal(string.Empty, e164);
        }

        [Fact]
        public void TryNormalize_ReturnsFalse_WhenLengthIsIncorrect()
        {
            var result = PhoneNormalizer.TryNormalize("090123456", out var e164); // 9 digits total
            Assert.False(result);
            Assert.Equal(string.Empty, e164);
        }

        [Fact]
        public void TryNormalize_ReturnsFalse_WhenStartsWith84ButWrongLength()
        {
            var result = PhoneNormalizer.TryNormalize("8490123456", out var e164); // 10 digits, starts with 84 but not 11/12
            Assert.False(result);
            Assert.Equal(string.Empty, e164);
        }

        [Fact]
        public void TryNormalize_ReturnsFalse_WhenStartsWith0084ButBodyLengthNotNine()
        {
            var result = PhoneNormalizer.TryNormalize("008490123456", out var e164); // body length 8
            Assert.False(result);
            Assert.Equal(string.Empty, e164);
        }

        [Fact]
        public void FormatForDisplay_ReturnsFormattedString_WhenE164IsValid()
        {
            var formatted = PhoneNormalizer.FormatForDisplay("+84901234567");
            Assert.Equal("0901.234.567", formatted);
        }

        [Fact]
        public void FormatForDisplay_ReturnsFormattedString_WhenInputWithoutPlus()
        {
            var formatted = PhoneNormalizer.FormatForDisplay("901234567");
            Assert.Equal("0901.234.567", formatted);
        }

        [Fact]
        public void FormatForDisplay_ReturnsOriginal_WhenBodyLengthIsNotNine()
        {
            var original = "+8412345";
            var formatted = PhoneNormalizer.FormatForDisplay(original);
            Assert.Equal(original, formatted);
        }

        [Fact]
        public void FormatForDisplay_ReturnsOriginal_WhenInputLengthIsNotNineAndNoPlus()
        {
            var original = "1234567890";
            var formatted = PhoneNormalizer.FormatForDisplay(original);
            Assert.Equal(original, formatted);
        }
    }
}
