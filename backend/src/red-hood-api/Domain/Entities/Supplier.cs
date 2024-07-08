using System.Diagnostics;

namespace RedHood.Domain.Entities;

/// <summary>
/// Represents a Supplier.
/// </summary>
[DebuggerDisplay("{Name,nq}")]
public class Supplier
{
    /// <summary>
    /// Gets or sets the ID of the supplier.
    /// </summary>
    public int Id { [DebuggerStepThrough] get; [DebuggerStepThrough] set; }

    /// <summary>
    /// Gets or sets the title of the supplier.
    /// </summary>
    public required string Name { [DebuggerStepThrough] get; [DebuggerStepThrough] set; }

}
