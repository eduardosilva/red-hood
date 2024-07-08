using System.Diagnostics;

namespace RedHood.Domain.Entities.Security;

/// <summary>
/// Represents a user.
/// </summary>
[DebuggerDisplay("{Email,nq")]
public class User
{
    /// <summary>
    /// Gets or sets the ID of the user.
    /// </summary>

    public int Id { [DebuggerStepThrough] get; [DebuggerStepThrough] set; }
    /// <summary>
    /// Gets or sets the Email of the user.
    /// </summary>
    public string? Email { [DebuggerStepThrough] get; [DebuggerStepThrough] set; }
}
