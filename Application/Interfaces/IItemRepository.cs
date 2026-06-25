using Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Interfaces
{
    public interface IItemRepository
    {
        Task<List<Item>> GetAllAsync();

        Task<Item> GetByIdAsync(int id);

        Task AddAsync(Item item);

        Task UpdateAsync(Item item);

        Task DeleteAsync(Item item);
    }
}
