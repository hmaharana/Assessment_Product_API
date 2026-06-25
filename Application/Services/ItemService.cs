using Application.DTOs;
using Application.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Services
{
    public class ItemService
    {
        private readonly IItemRepository _repository;

        public ItemService(IItemRepository repository)
        {
            _repository = repository;
        }

        public async Task<List<ItemDto>> GetAllAsync()
        {
            var items = await _repository.GetAllAsync();

            return items.Select(x => new ItemDto
            {
                Id = x.Id,
                ProductId = x.ProductId,
                Quantity = x.Quantity
            }).ToList();
        }
    }
}
