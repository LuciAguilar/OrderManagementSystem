using FluentAssertions;
using OrderManagementSystem.Models;

namespace OrderManagementSystem.UnitTests;

public class OrderItem_UnitTests
{
    // 1. Verifica el lanzamiento de una excepción al crear un OrderItem con un producto nulo:
    [Fact]
    public void Constructor_ProductNull()
    {
        // Arrange:
        Product product = null;

        // Act:
        Action act = () => new OrderItem(product, 1);

        // Assert:
        act.Should().Throw<ArgumentException>().WithMessage("Producto requerido");
    }


    // 2. Verifica el lanzamiento de una excepción al crear un OrderItem con una cantidad que no es válida (0 o negativa):
    [Fact]
    public void Constructor_InvalidQuantity()
    {
        // Arrange:
        var product = new Product("P1", "Producto", 100, 10);

        // Act:
        Action act = () => new OrderItem(product, 0);

        // Assert:
        act.Should().Throw<ArgumentException>().WithMessage("Cantidad inválida");
    }


    // 3. Verifica que el constructor de OrderItem funcione correctamente con datos válidos:
    [Fact]
    public void Constructor_Valid()
    {
        // Arrange:
        var product = new Product("P1", "Producto", 100, 10);

        // Act:
        var item = new OrderItem(product, 2);

        // Assert:
        item.Product.Should().Be(product);
        item.Quantity.Should().Be(2);
    }


    // 4. Verifica que el método GetSubtotal calcule correctamente el subtotal de un OrderItem:
    [Fact]
    public void GetSubtotal_CorrectCalculation()
    {
        // Arrange:
        var product = new Product("P1", "Producto", 100, 10);
        var item = new OrderItem(product, 3);

        // Act:
        var subtotal = item.GetSubtotal();

        // Assert:
        subtotal.Should().Be(300);
    }
}