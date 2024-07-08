using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using RedHood.Domain.Entities;
using RedHood.Infrastructure.Configuration;

namespace RedHood.Infrastructure.Databases;

/// <summary>
/// Represents the database context for the application, configured with tenant-specific settings.
/// </summary>
public class DataContext : DbContext
{
    private readonly TenantSettings _tenantSettings;

    /// <summary>
    /// Initializes a new instance of the <see cref="DataContext"/> class with specified options and tenant provider.
    /// </summary>
    /// <param name="options">The options to be used by the DbContext.</param>
    /// <param name="tenantSettings">The tenant settings for determining tenant-specific settings.</param>
    public DataContext(DbContextOptions<DataContext> options, IOptions<TenantSettings> tenantSettings) : base(options)
    {
        _tenantSettings = tenantSettings.Value;
    }

    /// <summary>
    /// Gets or sets the DbSet for Products.
    /// </summary>
    public DbSet<Product> Products { get; set; }

    /// <summary>
    /// Configures the model for the context during the creation process.
    /// </summary>
    /// <param name="modelBuilder">The builder being used to construct the model for the context.</param>
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // Set the default schema for the model based on the tenant
        string tenantSchema = _tenantSettings.Schema;
        modelBuilder.HasDefaultSchema(tenantSchema);

        base.OnModelCreating(modelBuilder);
    }
}