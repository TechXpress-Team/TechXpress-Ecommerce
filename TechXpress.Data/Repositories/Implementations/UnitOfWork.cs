using Microsoft.EntityFrameworkCore.Storage;
using TechXpress.Data.Context;
using TechXpress.Data.Entities;
using TechXpress.Data.Repositories.Interfaces;

namespace TechXpress.Data.Repositories.Implementations;

/// <summary>
/// Unit of Work implementation wrapping AppDbContext and exposing all repositories.
/// Ensures multiple changes commit or roll back together in one database transaction.
/// </summary>
public class UnitOfWork : IUnitOfWork
{
    private readonly AppDbContext _context;
    private IDbContextTransaction? _transaction;

    public UnitOfWork(AppDbContext context)
    {
        _context = context;
        Products = new ProductRepository(_context);
        Categories = new CategoryRepository(_context);
        Orders = new OrderRepository(_context);
        OrderDetails = new Repository<OrderDetail>(_context);
        Payments = new Repository<Payment>(_context);
        Promotions = new Repository<Promotion>(_context);
        ProcessedStripeEvents = new Repository<ProcessedStripeEvent>(_context);
        ContactMessages = new Repository<ContactMessage>(_context);
        Feedbacks = new Repository<Feedback>(_context);
    }

    public IProductRepository Products { get; }
    public ICategoryRepository Categories { get; }
    public IOrderRepository Orders { get; }
    public IRepository<OrderDetail> OrderDetails { get; }
    public IRepository<Payment> Payments { get; }
    public IRepository<Promotion> Promotions { get; }
    public IRepository<ProcessedStripeEvent> ProcessedStripeEvents { get; }
    public IRepository<ContactMessage> ContactMessages { get; }
    public IRepository<Feedback> Feedbacks { get; }

    public async Task<int> SaveChangesAsync() => await _context.SaveChangesAsync();

    public async Task BeginTransactionAsync()
    {
        if (_transaction is null)
            _transaction = await _context.Database.BeginTransactionAsync();
    }

    public async Task CommitTransactionAsync()
    {
        if (_transaction is not null)
        {
            await _transaction.CommitAsync();
            await _transaction.DisposeAsync();
            _transaction = null;
        }
    }

    public async Task RollbackTransactionAsync()
    {
        if (_transaction is not null)
        {
            await _transaction.RollbackAsync();
            await _transaction.DisposeAsync();
            _transaction = null;
        }
    }

    public void Dispose()
    {
        _transaction?.Dispose();
        _context.Dispose();
    }
}
