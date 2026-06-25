using Application.DTOs;
using Application.Interfaces;
using Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Services
{
    public class ProductService : IProductService
    {
        private readonly IProductRepository _repository;
       

        public ProductService(IProductRepository repository)
        {
            _repository = repository;
        }
        public async Task<int> CreateAsync(CreateProductDto dto)
        {
            var product = new Product
            {
                ProductName = dto.ProductName,
                CreatedBy = "Admin",
                CreatedOn = DateTime.UtcNow
            };

            await _repository.AddAsync(product);

            return product.Id;
        }

        public async Task DeleteAsync(int id)
        {
            var product = await _repository.GetByIdAsync(id);

            if (product == null)
                throw new Exception("Product not found");

            await _repository.DeleteAsync(product);
        }

        public async Task<List<ProductResponseDto>> GetAlldetailsAsync()
        {
            var products = await _repository.GetAllAsync();

            return products.Select(x => new ProductResponseDto
            {
                Id = x.Id,
                ProductName = x.ProductName
            }).ToList();
        }

        public async Task<PagedResult<ProductResponseDto>> GetpageAllAsync(int pageNumber, int pageSize)
        {
            var products = await _repository.GetPagedAsync(pageNumber, pageSize);

            var total = await _repository.CountAsync();

            return new PagedResult<ProductResponseDto>
            {
                PageNumber = pageNumber,
                PageSize = pageSize,
                TotalRecords = total,

                Data = products.Select(x => new ProductResponseDto
                {
                    Id = x.Id,
                    ProductName = x.ProductName
                }).ToList()
            };
        }

        public async Task<ProductResponseDto> GetByIdAsync(int id)
        {
            var product = await _repository.GetByIdAsync(id);

            if (product == null)
                return null;

            return new ProductResponseDto
            {
                Id = product.Id,
                ProductName = product.ProductName
            };
        }

        public async Task UpdateAsync(int id, UpdateProductDto dto)
        {
            var product = await _repository.GetByIdAsync(id);

            if (product == null)
                throw new Exception("Product not found");

            product.ProductName = dto.ProductName;
            product.ModifiedBy = "Admin";
            product.ModifiedOn = DateTime.UtcNow;

            await _repository.UpdateAsync(product);
        }
    }
}
