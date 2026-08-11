using WebBanDoNgotV3.Models;

namespace WebBanDoNgotV3.Services.Patterns.Repository
{
    public interface IOrderRepository : IRepository<HoaDon>
    {
        Task<IEnumerable<HoaDon>> GetOrdersByUserAsync(int userId);
        Task<HoaDon?> GetOrderWithDetailsAsync(int orderId, int userId);
    }
}
