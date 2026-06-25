using Application.DTOs;
using Application.Interfaces;
using Application.Services;
using Domain.Entities;
using Moq;

namespace API.Tests
{
    public class ProductServiceTests
    {
        private readonly Mock<IProductRepository> _repo;
        private readonly ProductService _service;

        public ProductServiceTests()
        {
            _repo = new Mock<IProductRepository>();
            _service = new ProductService(_repo.Object);
        }

        [Fact]
        public async Task CreateAsync_ShouldReturnProductId()
        {
            var dto = new CreateProductDto
            {
                ProductName = "Laptop"
            };

            _repo.Setup(x => x.AddAsync(It.IsAny<Product>()))
                 .Returns(Task.CompletedTask);

            var result = await _service.CreateAsync(dto);

            Assert.True(result >= 0);
        }

        [Fact]
        public async Task GetById_ShouldReturnProduct()
        {
            var product = new Product
            {
                Id = 1,
                ProductName = "Laptop"
            };

            _repo.Setup(x => x.GetByIdAsync(1))
                 .ReturnsAsync(product);

            var result = await _service.GetByIdAsync(1);

            Assert.NotNull(result);
            Assert.Equal("Laptop", result.ProductName);
        }

        [Fact]
        public async Task Delete_ShouldThrow_WhenProductNotFound()
        {
            _repo.Setup(x => x.GetByIdAsync(1))
                .ReturnsAsync((Product)null);

            await Assert.ThrowsAsync<Exception>(
                () => _service.DeleteAsync(1));
        }
    }
}
