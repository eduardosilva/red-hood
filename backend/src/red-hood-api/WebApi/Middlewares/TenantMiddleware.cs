using Microsoft.Extensions.Options;
using RedHood.Infrastructure;
using RedHood.Infrastructure.Configuration;

namespace RedHood.WebApi.Middlewares;

/// <summary>
/// Middleware to handle tenant-specific logic based on request headers.
/// </summary>
public class TenantMiddleware
{
    private readonly RequestDelegate _next;

    /// <summary>
    /// Initializes a new instance of the <see cref="TenantMiddleware"/> class.
    /// </summary>
    /// <param name="next">The next middleware in the pipeline.</param>
    public TenantMiddleware(RequestDelegate next)
    {
        _next = next;
    }

    /// <summary>
    /// Invokes the middleware logic.
    /// </summary>
    /// <param name="context">The HTTP context.</param>
    /// <param name="tenantSettings">The tenant settings.</param>
    /// <returns>A task that represents the completion of request processing.</returns>
    public async Task InvokeAsync(HttpContext context, IOptions<TenantSettings> tenantSettings)
    {
        // Retrieve tenant ID from request header
        var tenantId = context.Request.Headers["Tenant-Id"].FirstOrDefault();

        if (!string.IsNullOrEmpty(tenantId))
        {
            // Set the tenant schema based on the tenant ID
            // tenantSettings.SetTenantSchema(tenantId);
        }

        // Call the next middleware in the pipeline
        await _next(context);
    }
}

/// <summary>
/// Extension methods for adding the TenantMiddleware to the application pipeline.
/// </summary>
public static class TenantMiddlewareExtensions
{
    /// <summary>
    /// Adds the TenantMiddleware to the application's request pipeline.
    /// </summary>
    /// <param name="builder">The application builder.</param>
    /// <returns>The application builder with the middleware added.</returns>
    public static IApplicationBuilder UseTenantMiddleware(this IApplicationBuilder builder)
    {
        return builder.UseMiddleware<TenantMiddleware>();
    }
}