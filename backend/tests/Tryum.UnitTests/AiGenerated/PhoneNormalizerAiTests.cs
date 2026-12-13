using System;
using Tryum.Application.Common;
using Xunit;

namespace Tryum.UnitTests.AiGenerated
{
    public class PhoneNormalizerAiTests
    {
        [Fact]
        public void TryNormalize_ReturnsTrueAndNormalized_E164_ForStandardLocalNumber()
        {
            var input = "0901234567";
            var result = PhoneNormalizer.TryNormalize(input, out var e164);
            Assert.True(result);
            Assert.Equal("+84901234567", e164);
        }

        [Fact]
        public void TryNormalize_ReturnsTrueAndNormalized_E164_ForInternationalWithSpaces()
        {
            var input = "+84 901 234 567";
            var result = PhoneNormalizer.TryNormalize(input, out var e164);
            Assert.True(result);
            Assert.Equal("+84901234567", e164);
        }

        [Fact]
        public void TryNormalize_ReturnsTrueAndNormalized_E164_ForInternationalWithoutPlus()
        {
            var input = "84901234567";
            var result = PhoneNormalizer.TryNormalize(input, out var e164);
            Assert.True(result);
            Assert.Equal("+84901234567", e164);
        }

        [Fact]
        public void TryNormalize_ReturnsTrueAndNormalized_E164_ForInternationalWith0084Prefix()
        {
            var input = "0084 901 234 567";
            var result = PhoneNormalizer.TryNormalize(input, out var e164);
            Assert.True(result);
            Assert.Equal("+84901234567", e164);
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
        public void TryNormalize_ReturnsFalse_ForInvalidPrefix()
        {
            var result = PhoneNormalizer.TryNormalize("0123456789", out var e164);
            Assert.False(result);
            Assert.Equal(string.Empty, e164);
        }

        [Fact]
        public void TryNormalize_ReturnsFalse_ForTooShortNumber()
        {
            var result = PhoneNormalizer.TryNormalize("090123456", out var e164);
            Assert.False(result);
            Assert.Equal(string.Empty, e164);
        }

        [Fact]
        public void TryNormalize_ReturnsFalse_ForTooLongNumber()
        {
            var result = PhoneNormalizer.TryNormalize("09012345678", out var e164);
            Assert.False(result);
            Assert.Equal(string.Empty, e164);
        }

        [Fact]
        public void TryNormalize_ReturnsFalse_ForNonDigitCharactersInside()
        {
            var result = PhoneNormalizer.TryNormalize("09012a4567", out var e164);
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
        public void FormatForDisplay_ReturnsFormattedString_ForRawNineDigits()
        {
            var e164 = "901234567";
            var formatted = PhoneNormalizer.FormatForDisplay(e164);
            Assert.Equal("0901.234.567", formatted);
        }

        [Fact]
        public void FormatForDisplay_ReturnsOriginal_WhenBodyLengthIsNotNine()
        {
            var e164 = "+8412345";
            var formatted = PhoneNormalizer.FormatForDisplay(e164);
            Assert.Equal(e164, formatted);
        }

        [Fact]
        public void FormatForDisplay_ReturnsOriginal_WhenInputIsEmpty()
        {
            var e164 = string.Empty;
            var formatted = PhoneNormalizer.FormatForDisplay(e164);
            Assert.Equal(e164, formatted);
        }
    }
}
