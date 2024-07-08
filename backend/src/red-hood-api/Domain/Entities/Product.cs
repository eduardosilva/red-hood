using System.Diagnostics;

namespace RedHood.Domain.Entities;

/// <summary>
/// Represents a product.
/// </summary>
[DebuggerDisplay("{Title,nq}")]
public class Product
{
    /// <summary>
    /// Gets or sets the ID of the product.
    /// </summary>
    public int Id { [DebuggerStepThrough] get; [DebuggerStepThrough] set; }

    /// <summary>
    /// Gets or sets the title of the product.
    /// </summary>
    public required string Title { [DebuggerStepThrough] get; [DebuggerStepThrough] set; }

    /// <summary>
    /// Gets or sets the description of the product.
    /// </summary>
    public string? Description { [DebuggerStepThrough] get; [DebuggerStepThrough] set; }

    /// <summary>
    /// Gets or sets the manufacturer of the product.
    /// </summary>
    public required virtual Manufacturer Manufacturer { [DebuggerStepThrough] get;  [DebuggerStepThrough] set; }

    /// <summary>
    /// Gets or sets the supplier of the product.
    /// </summary>
    public required virtual Supplier Supplier { [DebuggerStepThrough] get;  [DebuggerStepThrough] set; }
}
