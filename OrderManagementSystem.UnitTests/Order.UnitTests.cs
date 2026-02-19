using FluentAssertions;
using OrderManagementSystem.Models;
namespace OrderManagementSystem.UnitTests;

public class Order_UnitTests
{

    // CONSTRUCTOR TEST  :
    // 1. Verifica que el constructor lance excepción si el Id es null:
    [Fact]
    public void Constructor_ShouldThrowException_WhenIdIsNull()
    {
        // Arrange:
        String id = null;

        // Act:
        Action act = () => new Order(id);

        //Assert:
        act.Should().Throw<ArgumentException>()
            .WithMessage("Id requerido");

    }

    // 2. Verifica que el constructor lance excepción si el Id está vacío o en blanco:
    [Fact]
    public void Constructor_ShouldThrowException_WhenIdIsEmpty()
    {
        // Arrange:
        string id = " ";

        // Act:
        Action act = () => new Order(id);

        // Assert:
        act.Should().Throw<ArgumentException>()
            .WithMessage("Id requerido");

    }

    // 3. Happy path: el constructor funciona con un Id válido:
    [Fact]
    public void Constructor_ShouldCreateOrder_WhenIdIsValid()
    {
        // Arrange:
        string id = "PO-001";

        // Act:
        var order = new Order(id);

        // Assert:
        order.Id.Should().Be("PO-001");
        order.Paid.Should().BeFalse();
        order.Items.Should().NotBeNull();
        order.Items.Should().BeEmpty();
    }




    // ID_ITEM TESTS:
    // 4. Verifica que CalculateTotal regrese 0 si no hay productos:
    [Fact]
    public void CalculateTotal_ShouldReturnZero_WhenNoItems()
    {
        // Arrange
        var order = new Order("PO-001");

        // Act
        var total = order.CalculateTotal();

        // Assert
        total.Should().Be(0);
    }

    // 5. Verifica que CalculateTotal calcule bien el total con al menos un producto:
    [Fact]
    public void CalculateTotal_ShouldReturnCorrectSum_WhenMultipleItems()
    {
        // Arrange
        var order = new Order("PO-002");

        var product1 = new Product("P1", "Producto 1", 100, 10);
        var product2 = new Product("P2", "Producto 2", 50, 10);

        var item1 = new OrderItem(product1, 1);
        var item2 = new OrderItem(product2, 2);

        order.AddItem(item1);
        order.AddItem(item2);


        // Act:
        var total = order.CalculateTotal();

        // Assert:
        total.Should().Be(200);

    }



    // MARK_AS_PAID TESTS:
    // 6. Verifica que MarkAsPaid cambie Paid a true:
    [Fact]
    public void MarkAsPaid_ShouldSetPaidToTrue()
    {
        // Arrange:
        var order = new Order("PO-003");

        // Act:
        order.MarkAsPaid();

        // Assert:
        order.Paid.Should().BeTrue();
    }

    // 7. Verifica que MarkAsPaid no ponga Paid en false:
    [Fact]
    public void MarkAsPaid_ShouldBeFalse_ByDefault()
    {
        // Arrange
        var order = new Order("PO-004");

        // Act
        var paidStatus = order.Paid;

        // Assert
        paidStatus.Should().BeFalse();
    }

    // 8. Verifica que llamar varias veces a MarkAsPaid no cambie Paid de nuevo a false:
    [Fact]
    public void MarkAsPaid_ShouldRemainTrue_IfCalledMultipleTimes()
    {
        // Arrange
        var order = new Order("PO-005");

        // Act
        order.MarkAsPaid();
        order.MarkAsPaid();

        // Assert
        order.Paid.Should().BeTrue();
    }

}