using Microsoft.AspNetCore.Antiforgery;
using Microsoft.AspNetCore.Mvc;

namespace MyPortfolioBackend.Controllers;

// Geeft de frontend een CSRF-token. De frontend stuurt dit token mee in de header X-CSRF-TOKEN
// bij elke schrijfactie. Tegelijk zet de API de bijbehorende antiforgery-cookie.
[ApiController]
[Route("api/security")]
public class SecurityController : ControllerBase
{
    private readonly IAntiforgery _antiforgery;

    public SecurityController(IAntiforgery antiforgery)
    {
        _antiforgery = antiforgery;
    }

    [HttpGet("csrf")]
    public IActionResult Csrf()
    {
        var tokens = _antiforgery.GetAndStoreTokens(HttpContext);
        return Ok(new { token = tokens.RequestToken });
    }
}
