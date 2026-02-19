using FluentAssertions;
using Moq;
using OrderManagementSystem.External;
using OrderManagementSystem.Models;
using OrderManagementSystem.Repository;
using OrderManagementSystem.Services;

namespace OrderManagementSystem.UnitTests;

public class OrderService_IntegrationTests
{

    // Verifica que se lance excepción cuando la orden no contiene items:
    [Fact]
    public void Checkout_EmptyOrder_ThrowsException()
    {
        // Arrange:
        var repository = new Mock<IOrderRepository>();
        var payment = new Mock<IPaymentGateway>();
        var inventory = new Mock<IInventoryService>();
        var discount = new DiscountService();
        var tax = new TaxService();

        var service = new OrderService(
            repository.Object,
            payment.Object,
            inventory.Object,
            discount,
            tax);

        var order = new Order("ORD-01");

        // Act:
        Action act = () => service.Checkout(order);

        // Assert:
        act.Should().Throw<InvalidOperationException>().WithMessage("Orden vacía");
    }


    // Verifica que el checkout retorne false cuando el pago falla:
    [Fact]
    public void Checkout_PaymentFails_ReturnsFalse()
    {

        // Arrange:
        var repository = new Mock<IOrderRepository>();
        var payment = new Mock<IPaymentGateway>();  
        payment.Setup(p => p.ProcessPayment(It.IsAny<decimal>()))
               .Returns(false);

        var inventory = new Mock<IInventoryService>();
        var discount = new DiscountService();
        var tax = new TaxService();

        var service = new OrderService(
            repository.Object,
            payment.Object,
            inventory.Object,
            discount,
            tax);

        var product = new Product("P1", "Producto", 100, 10);
        var item = new OrderItem(product, 1);
        var order = new Order("ORD-2");
        order.AddItem(item);


        // Act:
        var result = service.Checkout(order);


        // Assert:
        result.Should().BeFalse();
    }


    // Verifica que el checkout exitoso procese pago, actualice inventario y guarde la orden:
    [Fact]
    public void Checkout_Successful_ReturnsTrueAndMarksOrderPaid()
    {

        // Arrange:
        var repository = new Mock<IOrderRepository>();
        var payment = new Mock<IPaymentGateway>();
        payment.Setup(p => p.ProcessPayment(It.IsAny<decimal>()))
               .Returns(true);

        var inventory = new Mock<IInventoryService>();
        var discount = new DiscountService();
        var tax = new TaxService();

        var service = new OrderService(
            repository.Object,
            payment.Object,
            inventory.Object,
            discount,
            tax);

        var product = new Product("P1", "Producto", 100, 10);
        var item = new OrderItem(product, 2);
        var order = new Order("ORD-3");
        order.AddItem(item);


        // Act:
        var result = service.Checkout(order);


        // Assert:
        result.Should().BeTrue();
        order.Paid.Should().BeTrue();
        repository.Verify(r => r.Save(order), Times.Once);
        inventory.Verify(i => i.UpdateStock(product, 2), Times.Once);
    }

}