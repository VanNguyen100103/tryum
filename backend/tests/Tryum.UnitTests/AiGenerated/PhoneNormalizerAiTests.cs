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
            var input = "0123456789"; // starts with 0 then 1...
            var result = PhoneNormalizer.TryNormalize(input, out var e164);
            Assert.False(result);
            Assert.Equal(string.Empty, e164);
        }

        [Fact]
        public void TryNormalize_InvalidLength_ReturnsFalse()
        {
            var input = "8490123456"; // only 10 digits total, missing one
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
        public void FormatForDisplay_E164Number_ReturnsFormattedString()
        {
            var e164 = "+84901234567";
            var formatted = PhoneNormalizer.FormatForDisplay(e164);
            Assert.Equal("0901.234.567", formatted);
        }

        [Fact]
        public void FormatForDisplay_NumberWithoutPlus_ReturnsFormattedIfLengthIs9()
        {
            var input = "901234567";
            var formatted = PhoneNormalizer.FormatForDisplay(input);
            Assert.Equal("0901.234.567", formatted);
        }

        [Fact]
        public void FormatForDisplay_NumberWithIncorrectLength_ReturnsOriginal()
        {
            var input = "+84123456789"; // body length 9 but method formats anyway; test a length not equal to 9 after stripping +84
            var formatted = PhoneNormalizer.FormatForDisplay(input);
            // After stripping +84, body length is 9, so it will format. To test unchanged, use a length other than 9.
            var unchangedInput = "+8412345678"; // body length 8
            var unchanged = PhoneNormalizer.FormatForDisplay(unchangedInput);
            Assert.Equal(unchangedInput, unchanged);
        }

        [Fact]
        public void FormatForDisplay_Any9DigitBody_ReturnsZeroPrefixedFormattedString()
        {
            var input = "123456789";
            var formatted = PhoneNormalizer.FormatForDisplay(input);
            Assert.Equal("0123.456.789", formatted);
        }
    }
}
