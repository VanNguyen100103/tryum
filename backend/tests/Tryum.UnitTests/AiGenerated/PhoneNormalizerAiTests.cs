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
            var resultNull = PhoneNormalizer.TryNormalize(null, out var e164Null);
            var resultEmpty = PhoneNormalizer.TryNormalize(string.Empty, out var e164Empty);
            var resultWhiteSpace = PhoneNormalizer.TryNormalize("   ", out var e164WhiteSpace);

            Assert.False(resultNull);
            Assert.False(resultEmpty);
            Assert.False(resultWhiteSpace);
            Assert.Equal(string.Empty, e164Null);
            Assert.Equal(string.Empty, e164Empty);
            Assert.Equal(string.Empty, e164WhiteSpace);
        }

        [Fact]
        public void TryNormalize_NonMobilePrefix_ReturnsFalse()
        {
            var input = "0123456789";
            var result = PhoneNormalizer.TryNormalize(input, out var e164);
            Assert.False(result);
            Assert.Equal(string.Empty, e164);
        }

        [Fact]
        public void TryNormalize_InvalidInternationalPrefix_ReturnsFalse()
        {
            var input = "+84 123 456 789";
            var result = PhoneNormalizer.TryNormalize(input, out var e164);
            Assert.False(result);
            Assert.Equal(string.Empty, e164);
        }

        [Fact]
        public void TryNormalize_InsufficientDigits_ReturnsFalse()
        {
            var input = "84";
            var result = PhoneNormalizer.TryNormalize(input, out var e164);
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
        public void FormatForDisplay_InputWithoutPlus_ReturnsOriginalWhenLengthNotNine()
        {
            var e164 = "84901234567";
            var formatted = PhoneNormalizer.FormatForDisplay(e164);
            Assert.Equal(e164, formatted);
        }

        [Fact]
        public void FormatForDisplay_NonMobileButCorrectLength_ReturnsFormattedString()
        {
            var e164 = "+84123456789";
            var formatted = PhoneNormalizer.FormatForDisplay(e164);
            Assert.Equal("0123.456.789", formatted);
        }

        [Fact]
        public void FormatForDisplay_ShortInput_ReturnsOriginal()
        {
            var e164 = "+84";
            var formatted = PhoneNormalizer.FormatForDisplay(e164);
            Assert.Equal(e164, formatted);
        }
    }
}
