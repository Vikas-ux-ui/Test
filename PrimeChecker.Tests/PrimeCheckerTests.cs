using Xunit;

namespace PrimeChecker.Tests
{
    public class PrimeCheckerTests
    {
        [Theory]
        [InlineData(-5)]
        [InlineData(-1)]
        [InlineData(0)]
        [InlineData(1)]
        public void NonPositiveAndOne_ReturnFalse(long n)
        {
            Assert.False(PrimeChecker.IsPrime(n));
        }

        [Theory]
        [InlineData(2)]
        [InlineData(3)]
        [InlineData(5)]
        [InlineData(7)]
        [InlineData(11)]
        [InlineData(13)]
        [InlineData(17)]
        [InlineData(19)]
        public void KnownPrimes_ReturnTrue(long n)
        {
            Assert.True(PrimeChecker.IsPrime(n));
        }

        [Theory]
        [InlineData(4)]
        [InlineData(6)]
        [InlineData(8)]
        [InlineData(9)]
        [InlineData(10)]
        [InlineData(100)]
        [InlineData(999)]
        public void KnownComposites_ReturnFalse(long n)
        {
            Assert.False(PrimeChecker.IsPrime(n));
        }

        [Fact]
        public void LargePrime_ReturnTrue()
        {
            Assert.True(PrimeChecker.IsPrime(2147483647L)); // 2^31 - 1, a Mersenne prime
        }

        [Fact]
        public void LargeComposite_ReturnFalse()
        {
            Assert.False(PrimeChecker.IsPrime(2147483646L));
        }
    }
}
