using System.Net.Http.Json;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.Mvc.Testing.Handlers;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using MyPortfolioBackend.Data;
using MyPortfolioBackend.Dtos;

namespace MyPortfolioBackend.Tests;

public class TestFactory : WebApplicationFactory<Program>
{
    public const string Wachtwoord = "Test123!";

    private readonly SqliteConnection _connection = new("DataSource=:memory:");

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        _connection.Open();
        builder.UseEnvironment("Testing");
        builder.ConfigureServices(services =>
            services.AddDbContext<ApplicationDbContext>(options => options.UseSqlite(_connection)));
    }

    protected override IHost CreateHost(IHostBuilder builder)
    {
        var host = base.CreateHost(builder);

        using var scope = host.Services.CreateScope();
        scope.ServiceProvider.GetRequiredService<ApplicationDbContext>().Database.EnsureCreated();

        var userManager = scope.ServiceProvider.GetRequiredService<UserManager<IdentityUser>>();
        MaakGebruiker(userManager, "editor@test.nl", "Editor");
        MaakGebruiker(userManager, "admin@test.nl", "Admin");

        return host;
    }

    private static void MaakGebruiker(UserManager<IdentityUser> userManager, string email, string rol)
    {
        var user = new IdentityUser { UserName = email, Email = email };
        userManager.CreateAsync(user, Wachtwoord).Wait();
        userManager.AddToRoleAsync(user, rol).Wait();
    }

    protected override void Dispose(bool disposing)
    {
        base.Dispose(disposing);

        if (disposing)
        {
            _connection.Dispose();
        }
    }

    public ApplicationDbContext MaakDb()
    {
        _ = Services;

        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseSqlite(_connection)
            .Options;
        return new ApplicationDbContext(options);
    }

    public new HttpClient CreateClient() =>
        CreateDefaultClient(new CsrfHandler(), new CookieContainerHandler());

    public HttpClient CreateClientZonderCsrf() =>
        CreateDefaultClient(new CookieContainerHandler());

    public async Task<HttpClient> LoginAlsAsync(string email)
    {
        var client = CreateClient();
        await client.PostAsJsonAsync("/api/auth/login", new AccountDto { Email = email, Password = Wachtwoord });
        return client;
    }

    public async Task<HttpClient> LoginAlsGastAsync()
    {
        var email = $"gast{Guid.NewGuid():N}@test.nl";
        var client = CreateClient();
        await client.PostAsJsonAsync("/api/auth/register", new AccountDto { Email = email, Password = Wachtwoord });
        await client.PostAsJsonAsync("/api/auth/login", new AccountDto { Email = email, Password = Wachtwoord });
        return client;
    }
}

public class CsrfHandler : DelegatingHandler
{
    protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
    {
        if (request.Method != HttpMethod.Get && request.Method != HttpMethod.Head)
        {
            var tokenRequest = new HttpRequestMessage(HttpMethod.Get, new Uri(request.RequestUri!, "/api/security/csrf"));
            var tokenResponse = await base.SendAsync(tokenRequest, cancellationToken);
            var csrf = await tokenResponse.Content.ReadFromJsonAsync<CsrfToken>(cancellationToken);
            request.Headers.Add("X-CSRF-TOKEN", csrf!.Token);
        }

        return await base.SendAsync(request, cancellationToken);
    }

    private record CsrfToken(string Token);
}
