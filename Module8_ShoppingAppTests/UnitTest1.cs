
using Xunit;
using ShoppingApp;
using System;

namespace Module8_ShoppingAppTests
{
    public class DiscountCalculatorTests
    {
        private readonly DiscountCalculator calculator = new DiscountCalculator();

        // Test 1: Standard Discount
        [Fact]
        public void StandardDiscount_Returns900()
        {
            decimal result = calculator.CalculateFinalPrice(1000, 10);

            Assert.Equal(900, result);
        }

        // Test 2: Zero Discount
        [Fact]
        public void ZeroDiscount_ReturnsOriginalPrice()
        {
            decimal result = calculator.CalculateFinalPrice(1000, 0);

            Assert.Equal(1000, result);
        }

        // Test 3: Invalid Discount
        [Fact]
        public void InvalidDiscount_ThrowsException()
        {
            Assert.Throws<ArgumentException>(() =>
                calculator.CalculateFinalPrice(1000, 120));
        }

        // Test 4: Negative Price
        [Fact]
        public void NegativePrice_ThrowsException()
        {
            Assert.Throws<ArgumentException>(() =>
                calculator.CalculateFinalPrice(-100, 10));
        }
    }
}
