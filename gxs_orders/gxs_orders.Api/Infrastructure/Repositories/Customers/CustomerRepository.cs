using gxs_orders.Api.Application.Customers;
using gxs_orders.Api.Domain.Entities.Customers;
using gxs_orders.Api.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace gxs_orders.Api.Infrastructure.Repositories.Customers;

public class CustomerRepository(OrdersDbContext db) : ICustomerRepository
{
    public Task<Customer?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
        => db.Customers.FirstOrDefaultAsync(c => c.Id == id, cancellationToken);

    public async Task<IReadOnlyList<Customer>> ListAsync(CancellationToken cancellationToken = default)
        => await db.Customers.AsNoTracking().OrderBy(c => c.Name).ToListAsync(cancellationToken);

    public Task<bool> ExistsAsync(int id, CancellationToken cancellationToken = default)
        => db.Customers.AnyAsync(c => c.Id == id, cancellationToken);

    public Task<bool> EmailExistsAsync(string email, int? excludeId = null, CancellationToken cancellationToken = default)
    {
        string normalized = email.Trim().ToLowerInvariant();
        return db.Customers.AnyAsync(
            c => c.Email == normalized && (excludeId == null || c.Id != excludeId), cancellationToken);
    }

    public Task<bool> HasOrdersAsync(int id, CancellationToken cancellationToken = default)
        => db.Orders.AnyAsync(o => o.CustomerId == id, cancellationToken);

    public void Add(Customer customer) => db.Customers.Add(customer);

    public void Remove(Customer customer) => db.Customers.Remove(customer);
}
