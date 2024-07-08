namespace RedHood.Infrastructure.Configuration;

/// <summary>
/// Represents settings related to a tenant.
/// </summary>
public class TenantSettings
{
    /// <summary>
    /// Gets or sets the schema name associated with the tenant.
    /// </summary>
    public string? Schema { get; set; }
}