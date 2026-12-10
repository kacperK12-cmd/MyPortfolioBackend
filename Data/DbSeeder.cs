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

    // Zet per opdracht de projecten en blogposts in de database.
    // Een groep wordt alleen toegevoegd als geen enkel item ervan er al staat:
    // zo komen er geen dubbele en komt een verwijderd item niet steeds terug.
    private static async Task VoegStartinhoudToeAsync(ApplicationDbContext db)
    {
        const string websiteRepo = "https://github.com/kacperK12-cmd/portfolio-website";
        const string backendRepo = "https://github.com/kacperK12-cmd/MyPortfolioBackend";

        // Opdracht 1 en 2: de HTML/CSS/JavaScript-site (portfolio-website).
        await VoegGroepToeAsync(db,
            new[]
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
            },
            new[]
            {
                new Blogpost { Titel = "Mijn eerste ervaringen met HTML", Publicatiedatum = new DateTime(2026, 9, 7),
                    Inhoud = "Tijdens het maken van mijn portfolio heb ik geleerd hoe ik een webpagina opbouw met semantische HTML." },
                new Blogpost { Titel = "Werken met CSS", Publicatiedatum = new DateTime(2026, 9, 7),
                    Inhoud = "Ik heb geleerd hoe ik met CSS de vormgeving en responsive layout van mijn website kan aanpassen." },
            });

        // Opdracht 3 tot en met 6: deze repository (MyPortfolioBackend).
        await VoegGroepToeAsync(db,
            new[]
            {
                new Project { Titel = "REST-API met EF Core", Categorie = "Backend", GitHubUrl = backendRepo,
                    Datum = new DateTime(2026, 10, 13),
                    Beschrijving = "Opdracht 3: een ASP.NET Core Web API met Entity Framework Core en SQL Server. CRUD-endpoints voor projecten en blogposts, met services en DTO's." },
                new Project { Titel = "Inloggen, rollen en tests", Categorie = "Backend", GitHubUrl = backendRepo,
                    Datum = new DateTime(2026, 11, 25),
                    Beschrijving = "Opdracht 4: ASP.NET Core Identity met cookie-login, de rollen Gast, Editor en Admin, de policy CanEdit en xUnit-tests voor autorisatie." },
                new Project { Titel = "React-frontend", Categorie = "Frontend", GitHubUrl = backendRepo,
                    Datum = new DateTime(2026, 11, 30),
                    Beschrijving = "Opdracht 5: een React-app met Vite en React Router. Lijst- en detailpagina's, inloggen en registreren, en formulieren om projecten en blogposts te beheren." },
                new Project { Titel = "Docker en Azure", Categorie = "DevOps", GitHubUrl = backendRepo,
                    Datum = new DateTime(2026, 12, 6),
                    Beschrijving = "Opdracht 6: Dockerfiles en Docker Compose, een GitHub Actions-pipeline die test, bouwt en publiceert, en hosting op Azure Container Apps met Azure SQL." },
            },
            new[]
            {
                new Blogpost { Titel = "Mijn eerste API", Publicatiedatum = new DateTime(2026, 10, 13),
                    Inhoud = "Voor opdracht 3 bouwde ik mijn eerste API. Ik leerde hoe Entity Framework Core mijn klassen omzet naar tabellen met migraties, en waarom ik DTO's gebruik in plaats van de entiteiten zelf terug te sturen." },
                new Blogpost { Titel = "Wie mag wat?", Publicatiedatum = new DateTime(2026, 11, 25),
                    Inhoud = "In opdracht 4 voegde ik inloggen en rollen toe. Iedereen mag lezen, maar alleen een Editor of Admin mag toevoegen, wijzigen en verwijderen. Met tests controleer ik dat de API 401 of 403 geeft als dat moet." },
                new Blogpost { Titel = "Van HTML naar React", Publicatiedatum = new DateTime(2026, 11, 30),
                    Inhoud = "In opdracht 5 zette ik mijn portfolio om naar React. De inhoud komt nu uit mijn eigen API in plaats van uit vaste HTML. Componenten, state en React Router maakten de site veel makkelijker uit te breiden." },
                new Blogpost { Titel = "Mijn portfolio staat live", Publicatiedatum = new DateTime(2026, 12, 6),
                    Inhoud = "Voor opdracht 6 zette ik alles in Docker-containers en op Azure. Bij elke push test, bouwt en publiceert GitHub Actions de site automatisch. Lastig waren de regio's en de beveiliging met cookies en CSRF, maar het werkt." },
            });

        await db.SaveChangesAsync();
    }

    private static async Task VoegGroepToeAsync(ApplicationDbContext db, Project[] projecten, Blogpost[] blogposts)
    {
        var titels = projecten.Select(p => p.Titel).ToList();
        if (!await db.Projects.AnyAsync(p => titels.Contains(p.Titel)))
        {
            db.Projects.AddRange(projecten);
        }

        var blogTitels = blogposts.Select(b => b.Titel).ToList();
        if (!await db.Blogposts.AnyAsync(b => blogTitels.Contains(b.Titel)))
        {
            db.Blogposts.AddRange(blogposts);
        }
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
