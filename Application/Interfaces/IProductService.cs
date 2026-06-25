using Application.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Interfaces
{
    public interface IProductService
    {
        Task<List<ProductResponseDto>> GetAlldetailsAsync();

        Task<PagedResult<ProductResponseDto>> GetpageAllAsync(int pageNumber, int pageSize);

        Task<ProductResponseDto> GetByIdAsync(int id);

        Task<int> CreateAsync(CreateProductDto dto);

        Task UpdateAsync(int id, UpdateProductDto dto);

        Task DeleteAsync(int id);


    }
}
