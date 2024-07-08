using System.Diagnostics;

namespace RedHood.Domain.Entities;

/// <summary>
/// Represents a Manufacturer.
/// </summary>
[DebuggerDisplay("{Name,nq}")]
public class Manufacturer
{
    /// <summary>
    /// Gets or sets the ID of the manufacturer.
    /// </summary>
    public int Id { [DebuggerStepThrough] get; [DebuggerStepThrough] set; }

    /// <summary>
    /// Gets or sets the title of the manufacturer.
    /// </summary>
    public required string Name { [DebuggerStepThrough] get; [DebuggerStepThrough] set; }

}
