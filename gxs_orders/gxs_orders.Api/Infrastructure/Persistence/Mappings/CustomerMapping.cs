using gxs_orders.Api.Domain.Entities.Customers;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace gxs_orders.Api.Infrastructure.Persistence.Mappings;

public class CustomerMapping : IEntityTypeConfiguration<Customer>
{
    public void Configure(EntityTypeBuilder<Customer> builder)
    {
        builder.ToTable("Customers");
        builder.HasKey(c => c.Id);

        builder.Property(c => c.Name).IsRequired().HasMaxLength(200);
        builder.Property(c => c.Email).IsRequired().HasMaxLength(256);
        builder.Property(c => c.CreatedBy).IsRequired().HasMaxLength(100);
        builder.Property(c => c.UpdatedBy).HasMaxLength(100);

        builder.HasIndex(c => c.Email).IsUnique();

        DateTime seedDate = new DateTime(2026, 12, 5);
        builder.HasData(
            new Customer { Id = 1, Name = "Ana Pérez", Email = "ana.perez@example.com", CreatedAt = seedDate, CreatedBy = "system" },
            new Customer { Id = 2, Name = "Luis Gómez", Email = "luis.gomez@example.com", CreatedAt = seedDate, CreatedBy = "system" },
            new Customer { Id = 3, Name = "María López", Email = "maria.lopez@example.com", CreatedAt = seedDate, CreatedBy = "system" });
    }
}
