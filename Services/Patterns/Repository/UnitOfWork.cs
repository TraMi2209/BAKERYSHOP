using Microsoft.EntityFrameworkCore.Storage;
using WebBanDoNgotV3.Models;

namespace WebBanDoNgotV3.Services.Patterns.Repository
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly BakeryShopContext _context;
        private IProductRepository? _products;
        private IOrderRepository? _orders;

        public UnitOfWork(BakeryShopContext context)
        {
            _context = context;
        }

        public IProductRepository Products => _products ??= new ProductRepository(_context);
        public IOrderRepository Orders => _orders ??= new OrderRepository(_context);

        public async Task<int> SaveChangesAsync()
        {
            return await _context.SaveChangesAsync();
        }

        public async Task<IDbContextTransaction> BeginTransactionAsync()
        {
            return await _context.Database.BeginTransactionAsync();
        }

        public void Dispose()
        {
            _context.Dispose();
            GC.SuppressFinalize(this);
        }
    }
}
