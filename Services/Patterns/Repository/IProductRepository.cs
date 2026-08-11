using WebBanDoNgotV3.Models;

namespace WebBanDoNgotV3.Services.Patterns.Repository
{
    public interface IProductRepository : IRepository<SanPham>
    {
        Task<IEnumerable<SanPham>> GetFeaturedProductsAsync(int count);
        Task<IEnumerable<SanPham>> GetProductsByCategoryAsync(int categoryId);
    }
}
