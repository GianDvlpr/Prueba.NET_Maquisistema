using Maquisistema.Products.Application.Contracts;
using Maquisistema.Products.Application.Features.Products.Commands;
using Maquisistema.Products.Application.Features.Products.Queries;
using Maquisistema.Products.Domain.Entities;
using Moq;
using FluentAssertions;

namespace Maquisistema.Products.UnitTests;

public class ProductsTests
{
    private readonly Mock<IProductRepository> _repositoryMock;
    private readonly Mock<IDiscountService> _discountMock;
    private readonly Mock<IProductStatusCacheService> _cacheMock;

    public ProductsTests()
    {
        _repositoryMock = new Mock<IProductRepository>();
        _discountMock = new Mock<IDiscountService>();
        _cacheMock = new Mock<IProductStatusCacheService>();
    }

    [Fact]
    public async Task CreateProduct_Should_Add_Product_Successfully()
    {
        // Arrange
        var command = new CreateProductCommand { ProductId = 1, Name = "Test", Price = 100, Stock = 10, Description = "Desc", Status = 1 };
        _repositoryMock.Setup(r => r.GetByIdAsync(It.IsAny<int>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((Product?)null);

        var handler = new CreateProductCommandHandler(_repositoryMock.Object);

        // Act
        var result = await handler.Handle(command, CancellationToken.None);

        // Assert
        result.Should().Be(command.ProductId);
        _repositoryMock.Verify(r => r.AddAsync(It.IsAny<Product>(), It.IsAny<CancellationToken>()), Times.Once);
        _repositoryMock.Verify(r => r.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task GetProductById_Should_Return_Correct_Dto()
    {
        // Arrange
        var product = new Product(1, "Test", 1, 10, "Desc", 100);
        _repositoryMock.Setup(r => r.GetByIdAsync(1, It.IsAny<CancellationToken>()))
            .ReturnsAsync(product);
        _cacheMock.Setup(c => c.GetStatusNameAsync(1, It.IsAny<CancellationToken>()))
            .ReturnsAsync("Active");
        _discountMock.Setup(d => d.GetDiscountByProductIdAsync(1, It.IsAny<CancellationToken>()))
            .ReturnsAsync(10);

        var query = new GetProductByIdQuery { ProductId = 1 };
        var handler = new GetProductByIdQueryHandler(_repositoryMock.Object, _discountMock.Object, _cacheMock.Object);

        // Act
        var result = await handler.Handle(query, CancellationToken.None);

        // Assert
        result.Name.Should().Be("Test");
        result.StatusName.Should().Be("Active");
        result.Discount.Should().Be("10%");
        result.FinalPrice.Should().Be(90); // 100 * (100-10)/100
    }

    [Fact]
    public async Task UpdateProduct_Should_Update_Fields_Correctly()
    {
        // Arrange
        var product = new Product(1, "Old", 1, 10, "Old Desc", 100);
        _repositoryMock.Setup(r => r.GetByIdAsync(1, It.IsAny<CancellationToken>()))
            .ReturnsAsync(product);

        var command = new UpdateProductCommand { ProductId = 1, Name = "New", Price = 200, Stock = 5, Description = "New Desc", Status = 0 };
        var handler = new UpdateProductCommandHandler(_repositoryMock.Object);

        // Act
        await handler.Handle(command, CancellationToken.None);

        // Assert
        product.Name.Should().Be("New");
        product.Price.Should().Be(200);
        product.Status.Should().Be(0);
        _repositoryMock.Verify(r => r.UpdateAsync(It.IsAny<Product>(), It.IsAny<CancellationToken>()), Times.Once);
    }
}
