using PieShop.Application.Models;

namespace PieShop.Application.Services
{
    public interface IPieService
    {
        Task AddPieAsync(PieDto pieDto);
        Task<PieDto> GetPieAsync(Guid id);
        Task<IEnumerable<PieDto>> GetPiesAsync();
    }
}