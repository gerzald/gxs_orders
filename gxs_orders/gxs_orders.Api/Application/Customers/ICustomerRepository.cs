using gxs_orders.Api.Domain.Entities.Customers;

namespace gxs_orders.Api.Application.Customers;

public interface ICustomerRepository
{
    Task<Customer?> GetByIdAsync(int id, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Customer>> ListAsync(CancellationToken cancellationToken = default);
    Task<bool> ExistsAsync(int id, CancellationToken cancellationToken = default);
    Task<bool> EmailExistsAsync(string email, int? excludeId = null, CancellationToken cancellationToken = default);
    Task<bool> HasOrdersAsync(int id, CancellationToken cancellationToken = default);
    void Add(Customer customer);
    void Remove(Customer customer);
}
