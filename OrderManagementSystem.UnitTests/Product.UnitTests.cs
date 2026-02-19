using OrderManagementSystem.Models;
using FluentAssertions;

namespace OrderManagementSystem.UnitTests;

public class Product_UnitTests
{
    // Verifica que se pueda crear un producto con datos válidos:
    [Fact(DisplayName = "Product_CreateProduct_Valid")]
    public void CreateProductValid()
    {
        // Act:
        var product = new Product("1", "producto", 10, 12);

        // Assert:
        product.Id.Should().Be("1");
        product.Price.Should().Be(10);
        product.Stock.Should().Be(12);

    }

    // Verifica que no se pueda crear un producto con un Id vacío:
    [Fact(DisplayName = "Product_CreateProduct_InvalidId")]
    public void CreateProductInvalidId()
    {
        // Act:
        Action act = () => new Product("", "producto", 10, 12);

        // Assert:
        act.Should()
           .Throw<ArgumentException>()
           .WithMessage("Id requerido");
    }

    // Verifica que no se pueda crear un producto con un precio negativo:
    [Fact(DisplayName = "Product_CreateProduct_InvalidStock")]
    public void CreateProductInvalidStock()
    {
        // Act:
        Action act = () => new Product("1", "producto", 10, -1);

        // Assert:
        act.Should()
           .Throw<ArgumentException>()
           .WithMessage("Stock inválido");
    }


    // Verifica que se pueda reducir el stock de un producto correctamente:
    [Fact(DisplayName = "Product_ReduceStock_Success")]
    public void ReduceStockSuccess()
    {
        // Arrange:
        var product = new Product("1", "producto", 10, 10);

        // Act:
        product.ReduceStock(5);

        // Assert:
        product.Stock.Should().Be(5);
    }
}