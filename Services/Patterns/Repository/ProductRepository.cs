using Microsoft.EntityFrameworkCore;
using WebBanDoNgotV3.Models;

namespace WebBanDoNgotV3.Services.Patterns.Repository
{
    public class ProductRepository : Repository<SanPham>, IProductRepository
    {
        public ProductRepository(BakeryShopContext context) : base(context)
        {
        }

        public async Task<IEnumerable<SanPham>> GetFeaturedProductsAsync(int count)
        {
            return await _dbSet.AsNoTracking()
                .Where(p => p.SoLuongTon > 0)
                .OrderByDescending(p => p.IdSp)
                .Take(count)
                .ToListAsync();
        }

        public async Task<IEnumerable<SanPham>> GetProductsByCategoryAsync(int categoryId)
        {
            return await _dbSet.AsNoTracking()
                .Where(p => p.IdLoaiSp == categoryId)
                .ToListAsync();
        }
    }
}
