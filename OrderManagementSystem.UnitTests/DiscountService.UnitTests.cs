using FluentAssertions;
using OrderManagementSystem.Services;

namespace OrderManagementSystem.UnitTests;

public class DiscountService_UnitTests
{

    // 1. Verifica que el método aplique correctamente un 15% de descuento al total:
    [Fact]
    public void ApplyDiscount_Over10000()
    {
        //Arrange:
        var service = new DiscountService();
        decimal total = 12000;

        // Act:
        var result = service.ApplyDiscount(total);

        // Assert:
        result.Should().Be(12000 * 0.85m);

    }


    // 2. Verifica que el método aplique correctamente un 10% de descuento al total:
    [Fact]
    public void ApplyDiscount_Over5000()
    {
        // Arrange
        var service = new DiscountService();
        decimal total = 6000;

        // Act
        var result = service.ApplyDiscount(total);

        // Assert
        result.Should().Be(6000 * 0.90m);
    }


    // 3. Verifica que el método no aplique ningún descuento al total:
    [Fact]
    public void ApplyDiscount_NoDiscount()
    {
        // Arrange
        var service = new DiscountService();
        decimal total = 4000;

        // Act
        var result = service.ApplyDiscount(total);

        // Assert
        result.Should().Be(4000);
    }
}