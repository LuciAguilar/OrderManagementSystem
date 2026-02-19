using FluentAssertions;
using OrderManagementSystem.Services;

namespace OrderManagementSystem.UnitTests;

public class TaxService_UnitTests
{
    // Verifica que el método aplique bien el impuesto a una cantidad normal:
    [Fact(DisplayName = "TaxService_ApplyTax_NormalAmount")]
    public void ApplyTaxNormalAmount()
    {
        // Arrange:
        var service = new TaxService();
        decimal amount = 100;

        // Act:
        var result = service.ApplyTax(amount);

        // Assert:
        result.Should().Be(116);
    }

    // Verifica que el método maneje correctamente una cantidad en cero, sin aplicar impuestos:
    [Fact(DisplayName = "TaxService_ApplyTax_ZeroAmount")]
    public void ApplyTaxZeroAmount()
    {
        // Arrange
        var service = new TaxService();
        decimal amount = 0;

        // Act
        var result = service.ApplyTax(amount);

        // Assert
        result.Should().Be(0);
    }

}