using Application.DTOs;
using Application.Interfaces;
using Application.Services;
using Domain.Entities;
using Moq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Tests
{
    public class ProductServiceTests
    {
        [Fact]
        public async Task CreateProduct_ShouldReturnId()
        {
            var mockRepo =
                new Mock<IProductRepository>();

            mockRepo.Setup(x => x.AddAsync(It.IsAny<Product>())).Returns(Task.CompletedTask);

            var service =
                new ProductService(mockRepo.Object);

            var dto = new CreateProductDto
            {
                ProductName = "Laptop"
            };

            var result =
                await service.CreateAsync(dto);

            Assert.Equal(1, result);
        }
    }
}
