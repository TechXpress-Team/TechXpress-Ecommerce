using TechXpress.Data.Entities;

namespace TechXpress.Data.Repositories.Interfaces;

/// <summary>
/// Unit of Work coordinates multiple repositories over a single AppDbContext.
/// Ensures related database changes (e.g., confirming an order and deducting stock) commit together atomically.
/// </summary>
public interface IUnitOfWork : IDisposable
{
    IProductRepository Products { get; }
    ICategoryRepository Categories { get; }
    IOrderRepository Orders { get; }
    IRepository<OrderDetail> OrderDetails { get; }
    IRepository<Payment> Payments { get; }
    IRepository<Promotion> Promotions { get; }
    IRepository<ProcessedStripeEvent> ProcessedStripeEvents { get; }
    IRepository<ContactMessage> ContactMessages { get; }
    IRepository<Feedback> Feedbacks { get; }

    Task<int> SaveChangesAsync();
    Task BeginTransactionAsync();
    Task CommitTransactionAsync();
    Task RollbackTransactionAsync();
}
