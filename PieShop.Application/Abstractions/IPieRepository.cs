using PieShop.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace PieShop.Application.Abstractions
{
    public interface IPieRepository
    {
        Task<IEnumerable<Pie>> GetPiesAsync();
        Task<Pie?> GetPieAsync(Guid id);
        Task<Pie> AddPieAsync(Pie pie);
        Task UpdatePieAsync(Pie pie);
        Task DeletePieAsync(Pie pie);
    }
}
