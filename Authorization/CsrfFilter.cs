using Microsoft.AspNetCore.Antiforgery;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace MyPortfolioBackend.Authorization;

// Controllerfilter voor CSRF-bescherming (zoals in MovieLab).
// Bij elke schrijfactie (POST, PUT, DELETE) moet het antiforgery-token in de header X-CSRF-TOKEN
// passen bij de antiforgery-cookie. Klopt dat niet, dan geeft de API 400.
// Lezen (GET) blijft zonder token mogelijk.
public class CsrfFilter : IAsyncAuthorizationFilter
{
    private readonly IAntiforgery _antiforgery;

    public CsrfFilter(IAntiforgery antiforgery)
    {
        _antiforgery = antiforgery;
    }

    public async Task OnAuthorizationAsync(AuthorizationFilterContext context)
    {
        var methode = context.HttpContext.Request.Method;
        if (HttpMethods.IsGet(methode) || HttpMethods.IsHead(methode) || HttpMethods.IsOptions(methode))
        {
            return;
        }

        try
        {
            await _antiforgery.ValidateRequestAsync(context.HttpContext);
        }
        catch (AntiforgeryValidationException)
        {
            context.Result = new BadRequestObjectResult(new { error = "Ongeldig of ontbrekend CSRF-token." });
        }
    }
}
