using Domain.Entities;
using Infrastructure.Data;
using Infrastructure.Data.Repositories;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.Tests
{
    public class ProductRepositoryTests
    {
        private ApplicationDbContext GetDbContext()
        {
            var options =
                new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString())
                .Options;

            return new ApplicationDbContext(options);
        }

        [Fact]
        public async Task AddProduct_ShouldSave()
        {
            var context = GetDbContext();

            var repo =
                new ProductRepository(context);

            var product = new Product
            {
                ProductName = "Laptop",
                CreatedBy = "Admin",
                CreatedOn = DateTime.UtcNow
            };

            await repo.AddAsync(product);

            var result = await repo.GetByIdAsync(product.Id);

            Assert.NotNull(result);
        }
    }
}
