using CooperativeProcurement.Core.Interfaces;
using CooperativeProcurement.Core.Models;
using CooperativeProcurement.Core.Services;
using FluentAssertions;
using Moq;
using Xunit;

namespace CooperativeProcurement.Tests;

public class PurchaseOrderTests
{
    [Fact]
    public void OrderItem_TotalPrice_ShouldCalculateCorrectly()
    {
        var item = new OrderItem
        {
            Name = "Ноутбук",
            Quantity = 3,
            UnitPrice = 50000m
        };

        item.TotalPrice.Should().Be(150000m);
    }

    [Fact]
    public void PurchaseOrder_TotalAmount_ShouldSumAllItems()
    {
        var order = new PurchaseOrder
        {
            SupplierName = "ООО Поставщик",
            Items = new List<OrderItem>
            {
                new() { Name = "Монитор", Quantity = 2, UnitPrice = 15000m },
                new() { Name = "Клавиатура", Quantity = 1, UnitPrice = 3000m }
            }
        };

        order.TotalAmount.Should().Be(33000m);
    }

    [Fact]
    public async Task CreateOrderAsync_WithValidOrder_ShouldSaveAndReturnOrder()
    {
        var mockRepo = new Mock<IPurchaseOrderRepository>();
        var service = new PurchaseOrderService(mockRepo.Object);
        var items = new List<OrderItem>
        {
            new() { Name = "Мышь", Quantity = 5, UnitPrice = 1000m }
        };

        mockRepo.Setup(r => r.CreateAsync(It.IsAny<PurchaseOrder>()))
                .ReturnsAsync((PurchaseOrder o) => o);

        var result = await service.CreateOrderAsync("ООО Техно", items);

        result.Should().NotBeNull();
        result.SupplierName.Should().Be("ООО Техно");
        result.Status.Should().Be(OrderStatus.Draft);
        mockRepo.Verify(r => r.CreateAsync(It.IsAny<PurchaseOrder>()), Times.Once);
    }

    [Fact]
    public async Task CreateOrderAsync_WithEmptySupplier_ShouldThrowException()
    {
        var mockRepo = new Mock<IPurchaseOrderRepository>();
        var service = new PurchaseOrderService(mockRepo.Object);
        var items = new List<OrderItem>
        {
            new() { Name = "Мышь", Quantity = 1, UnitPrice = 1000m }
        };

        await Assert.ThrowsAsync<ArgumentException>(() => service.CreateOrderAsync("", items));
    }
}
