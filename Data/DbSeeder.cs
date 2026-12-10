using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using MyPortfolioBackend.Entities;

namespace MyPortfolioBackend.Data;

// Maakt de rollen, een Editor- en Admin-gebruiker en de startinhoud aan (lokaal en op Azure).
// De startinhoud zijn de projecten en blogposts uit opdracht 1 en 2 (portfolio-website).
// E-mail en wachtwoord komen uit user-secrets/.env of Azure-secrets, dus er staan geen wachtwoorden in de repository.
public static class DbSeeder
{
    public static async Task SeedAsync(IServiceProvider services, IConfiguration config)
    {
        await using var scope = services.CreateAsyncScope();
        var userManager = scope.ServiceProvider.GetRequiredService<UserManager<IdentityUser>>();
        var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();

        foreach (var rol in new[] { "Gast", "Editor", "Admin" })
        {
            if (!await roleManager.RoleExistsAsync(rol))
            {
                await roleManager.CreateAsync(new IdentityRole(rol));
            }
        }

        await MaakGebruikerAsync(userManager, config["Seed:EditorEmail"], config["Seed:EditorPassword"], "Editor");
        await MaakGebruikerAsync(userManager, config["Seed:AdminEmail"], config["Seed:AdminPassword"], "Admin");

        var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        await VoegStartinhoudToeAsync(db);
    }

    // Zet de projecten en blogposts uit opdracht 1 en 2 in de database.
    // Alleen als geen enkele ervan er al staat: zo komt een verwijderd project niet steeds terug.
    private static async Task VoegStartinhoudToeAsync(ApplicationDbContext db)
    {
        const string websiteRepo = "https://github.com/kacperK12-cmd/portfolio-website";
        const string backendRepo = "https://github.com/kacperK12-cmd/MyPortfolioBackend";

        var projecten = new[]
        {
            new Project { Titel = "Persoonlijke portfolio website", Categorie = "Portfolio", GitHubUrl = websiteRepo,
                Datum = new DateTime(2026, 9, 7),
                Beschrijving = "Een responsieve portfoliosite met meerdere pagina's, duidelijke navigatie en een toegankelijke opzet." },
            new Project { Titel = "HTML & CSS basis", Categorie = "Basis", GitHubUrl = websiteRepo,
                Datum = new DateTime(2026, 9, 14),
                Beschrijving = "Eerste opdracht voor het vak WPFW, gericht op semantische HTML en CSS." },
            new Project { Titel = "Project & PD", Categorie = "PD", GitHubUrl = string.Empty,
                Datum = new DateTime(2026, 9, 21),
                Beschrijving = "Geleerd hoe ik mij voorbereid en een planning maak waarin ik rekening houd met werk en andere behoeften." },
            new Project { Titel = "Portfolio uitbreiden", Categorie = "Portfolio", GitHubUrl = websiteRepo,
                Datum = new DateTime(2026, 9, 28),
                Beschrijving = "Mijn portfolio uitgebreid met JavaScript: een projectenfilter, het weer in Den Haag en een gecontroleerd contactformulier." },
            new Project { Titel = "Portfolio verbeteren", Categorie = "Portfolio", GitHubUrl = websiteRepo,
                Datum = new DateTime(2026, 10, 5),
                Beschrijving = "Verbeteringen op basis van feedback: duidelijkere foutmeldingen, meer ruimte rond het filter en een duidelijkere blogknop." },
            new Project { Titel = "Portfolio-API en React-frontend", Categorie = "Backend", GitHubUrl = backendRepo,
                Datum = new DateTime(2026, 11, 30),
                Beschrijving = "ASP.NET Core API met Identity en rollen, een React-frontend en automatische publicatie op Azure met Docker en GitHub Actions." },
        };

        var titels = projecten.Select(p => p.Titel).ToList();
        if (!await db.Projects.AnyAsync(p => titels.Contains(p.Titel)))
        {
            db.Projects.AddRange(projecten);
        }

        var blogposts = new[]
        {
            new Blogpost { Titel = "Mijn eerste ervaringen met HTML", Publicatiedatum = new DateTime(2026, 9, 7),
                Inhoud = "Tijdens het maken van mijn portfolio heb ik geleerd hoe ik een webpagina opbouw met semantische HTML." },
            new Blogpost { Titel = "Werken met CSS", Publicatiedatum = new DateTime(2026, 9, 7),
                Inhoud = "Ik heb geleerd hoe ik met CSS de vormgeving en responsive layout van mijn website kan aanpassen." },
        };

        var blogTitels = blogposts.Select(b => b.Titel).ToList();
        if (!await db.Blogposts.AnyAsync(b => blogTitels.Contains(b.Titel)))
        {
            db.Blogposts.AddRange(blogposts);
        }

        await db.SaveChangesAsync();
    }

    private static async Task MaakGebruikerAsync(
        UserManager<IdentityUser> userManager, string? email, string? wachtwoord, string rol)
    {
        // Geen gegevens in user-secrets? Dan slaan we deze gebruiker over.
        if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(wachtwoord))
        {
            return;
        }

        var user = await userManager.FindByEmailAsync(email);
        if (user is null)
        {
            user = new IdentityUser { UserName = email, Email = email, EmailConfirmed = true };
            var result = await userManager.CreateAsync(user, wachtwoord);
            if (!result.Succeeded)
            {
                throw new InvalidOperationException(
                    $"Seed-gebruiker {email} kon niet worden gemaakt: " +
                    string.Join(", ", result.Errors.Select(e => e.Description)));
            }
        }
        else if (!await userManager.CheckPasswordAsync(user, wachtwoord))
        {
            // Bestaande gebruiker met een ander wachtwoord: lokaal gelijkzetten aan user-secrets.
            await userManager.RemovePasswordAsync(user);
            var result = await userManager.AddPasswordAsync(user, wachtwoord);
            if (!result.Succeeded)
            {
                throw new InvalidOperationException(
                    $"Wachtwoord van {email} kon niet worden ingesteld: " +
                    string.Join(", ", result.Errors.Select(e => e.Description)));
            }
        }

        if (!await userManager.IsInRoleAsync(user, rol))
        {
            await userManager.AddToRoleAsync(user, rol);
        }
    }
}
