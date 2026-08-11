using Microsoft.EntityFrameworkCore;
using WebBanDoNgotV3.Models;

namespace WebBanDoNgotV3.Services.Patterns.Repository
{
    public class OrderRepository : Repository<HoaDon>, IOrderRepository
    {
        public OrderRepository(BakeryShopContext context) : base(context)
        {
        }

        public async Task<IEnumerable<HoaDon>> GetOrdersByUserAsync(int userId)
        {
            return await _dbSet.AsNoTracking()
                .Where(o => o.IdUser == userId)
                .OrderByDescending(o => o.NgayLapHd)
                .ToListAsync();
        }

        public async Task<HoaDon?> GetOrderWithDetailsAsync(int orderId, int userId)
        {
            return await _dbSet.AsNoTracking()
                .Include(o => o.ChiTietHds)
                .ThenInclude(c => c.IdSpNavigation)
                .FirstOrDefaultAsync(o => o.IdHd == orderId && o.IdUser == userId);
        }
    }
}
