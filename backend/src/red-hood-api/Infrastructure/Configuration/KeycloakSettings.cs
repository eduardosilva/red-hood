namespace RedHood.Infrastructure.Configuration;

/// <summary>
/// Represents settings related to Keycloak authentication and authorization.
/// </summary>
public class KeycloakSettings
{
    /// <summary>
    /// Gets or sets the URL of the Keycloak server.
    /// </summary>
    public string? Url { get; set; }
    
    /// <summary>
    /// Gets or sets the token used for authentication with Keycloak.
    /// </summary>
    public string? Token { get; set; }
    
    /// <summary>
    /// Gets or sets the client ID used to identify the client application in Keycloak.
    /// </summary>
    public string? ClientId { get; set; }
}