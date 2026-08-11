using Microsoft.EntityFrameworkCore.Storage;

namespace WebBanDoNgotV3.Services.Patterns.Repository
{
    public interface IUnitOfWork : IDisposable
    {
        IProductRepository Products { get; }
        IOrderRepository Orders { get; }
        Task<int> SaveChangesAsync();
        Task<IDbContextTransaction> BeginTransactionAsync();
    }
}
