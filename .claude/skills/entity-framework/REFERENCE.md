# EF Core Entity + Configuration — Full Reference Example

```csharp
// Domain/Entities/Customer.cs
namespace Acme.Domain.Entities;

public class Customer
{
    public Guid Id { get; private set; }
    public string Email { get; private set; } = default!;
    public string DisplayName { get; private set; } = default!;
    public CustomerTier Tier { get; private set; } = CustomerTier.Standard;
    public Address? BillingAddress { get; private set; }
    public byte[] RowVersion { get; private set; } = default!;

    private readonly List<Order> _orders = [];
    public IReadOnlyCollection<Order> Orders => _orders.AsReadOnly();

    private Customer() { } // EF Core materialization

    public static Customer Create(string email, string displayName)
    {
        if (string.IsNullOrWhiteSpace(email))
            throw new ArgumentException("Email is required.", nameof(email));

        return new Customer
        {
            Id = Guid.CreateVersion7(),
            Email = email,
            DisplayName = displayName
        };
    }
}
```

```csharp
// Infrastructure/Persistence/Configurations/CustomerConfiguration.cs
namespace Acme.Infrastructure.Persistence.Configurations;

public class CustomerConfiguration : IEntityTypeConfiguration<Customer>
{
    public void Configure(EntityTypeBuilder<Customer> builder)
    {
        builder.ToTable("Customers");

        builder.HasKey(c => c.Id);

        builder.Property(c => c.Email)
               .IsRequired()
               .HasMaxLength(320); // RFC 5321 max email length

        builder.HasIndex(c => c.Email).IsUnique();

        builder.Property(c => c.DisplayName)
               .IsRequired()
               .HasMaxLength(200);

        builder.Property(c => c.Tier)
               .HasConversion<string>()
               .HasMaxLength(20);

        builder.OwnsOne(c => c.BillingAddress, address =>
        {
            address.Property(a => a.Line1).HasMaxLength(200);
            address.Property(a => a.PostalCode).HasMaxLength(20);
        });

        builder.HasMany(c => c.Orders)
               .WithOne()
               .HasForeignKey("CustomerId")
               .OnDelete(DeleteBehavior.Restrict);

        builder.Property(c => c.RowVersion).IsRowVersion();

        builder.HasData(
            // Seed data only for reference/lookup-style data, never for
            // transactional business data.
        );
    }
}
```

```csharp
// Infrastructure/Persistence/AppDbContext.cs
namespace Acme.Infrastructure.Persistence;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<Customer> Customers => Set<Customer>();
    public DbSet<Order> Orders => Set<Order>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);
    }
}
```

## Reading a customer efficiently (no-tracking + projection)

```csharp
public async Task<CustomerSummaryDto?> GetSummaryAsync(Guid id, CancellationToken ct) =>
    await dbContext.Customers
        .AsNoTracking()
        .Where(c => c.Id == id)
        .Select(c => new CustomerSummaryDto(c.Id, c.DisplayName, c.Orders.Count))
        .SingleOrDefaultAsync(ct);
```

This produces a single SQL query with no navigation-property lazy-loading
and no full entity materialization — the recommended default shape for API
read paths.
