using Microsoft.AspNetCore.Mvc;

namespace RedHood.WebApi.Controllers;

/// <summary>
/// Provides authentication-related endpoints.
/// </summary>
[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    /// <summary>
    /// Handles the login request.
    /// </summary>
    /// <returns>An <see cref="IActionResult"/> indicating the result of the login operation.</returns>
    /// <remarks>
    /// This endpoint is used to authenticate users. 
    /// </remarks>
    [HttpPost("login")]
    public IActionResult Login()
    {
        return Ok();
    }
}