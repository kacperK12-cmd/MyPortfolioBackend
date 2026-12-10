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
                    Inhoud = "Mijn eerste opdracht voor WPFW was een eigen portfoliosite bouwen. Ik had wel eens een beetje HTML gezien, maar nog nooit zelf een hele site opgezet.\n\n"
                        + "Het eerste wat ik leerde, is dat HTML niet alleen over hoe iets eruitziet gaat, maar over wat iets is. Een kopje is een h1 of h2, de navigatie staat in een nav, en de inhoud in main en article. Zo snapt een schermlezer of zoekmachine ook hoe je pagina in elkaar zit.\n\n"
                        + "Ik maakte drie pagina's: een startpagina met wie ik ben, een pagina met projecten en een blog. Ik zette de taal van de pagina op Nederlands en gaf mijn foto een goede alt-tekst. Dat lijken kleine dingen, maar ze maken je site voor meer mensen bruikbaar.\n\n"
                        + "Ik gebruikte vanaf het begin Git, zodat ik elke stap kon terugzien. Dat bleek later heel handig." },
                new Blogpost { Titel = "Werken met CSS", Publicatiedatum = new DateTime(2026, 9, 7),
                    Inhoud = "Toen de HTML stond, zag mijn site er nog heel kaal uit. Met CSS ging ik hem vormgeven.\n\n"
                        + "Ik koos een rustige kleur, een duidelijk lettertype en genoeg ruimte tussen de onderdelen. Mijn projecten zette ik in kaarten naast elkaar met flexbox en grid. Het lastigste was zorgen dat alles er ook op een telefoon goed uitziet. Met media queries verandert de indeling op een smal scherm, zodat de kaarten onder elkaar komen te staan.\n\n"
                        + "Ik lette ook op contrast en focusranden. Als je met het toetsenbord door de site gaat, moet je kunnen zien waar je bent.\n\n"
                        + "Ik heb gemerkt dat kleine aanpassingen, zoals wat meer witruimte, een site veel rustiger maken." },
            });

        // Blogpost over opdracht 2, later toegevoegd: een eigen groep, zodat hij ook verschijnt
        // als de andere blogposts van opdracht 1 en 2 al in de database staan.
        await VoegGroepToeAsync(db,
            Array.Empty<Project>(),
            new[]
            {
                new Blogpost { Titel = "Mijn site komt tot leven met JavaScript", Publicatiedatum = new DateTime(2026, 9, 28),
                    Inhoud = "In opdracht 2 voegde ik JavaScript toe. Mijn site was tot dan toe alleen iets om naar te kijken. Nu kon je er ook iets mee doen.\n\n"
                        + "Op de projectenpagina maakte ik een filter. Je kiest een categorie en je ziet alleen de projecten die daarbij horen. De projecten staan in een lijst in JavaScript en worden met createElement op de pagina gezet.\n\n"
                        + "Op de startpagina haal ik met fetch het weer in Den Haag op bij Open-Meteo. Ik leerde dat zo'n verzoek ook mis kan gaan. Daarom vang ik fouten op en laat ik dan een nette melding zien in plaats van niets.\n\n"
                        + "Verder kreeg mijn contactformulier een controle. Vul je iets niet of verkeerd in, dan zie je direct onder het veld wat er mis is. Op mijn blog kun je een bericht tonen en verbergen met een knop.\n\n"
                        + "Na feedback heb ik de foutmeldingen duidelijker gemaakt en meer ruimte rond het filter gegeven. Het voelde goed dat mijn site daar echt beter van werd." },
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
                    Inhoud = "Na twee opdrachten met alleen HTML, CSS en JavaScript begon ik in oktober aan iets heel anders: een eigen backend. Tot dan toe stonden mijn projecten gewoon vast in een JavaScript-bestand. Nu wilde ik ze in een echte database hebben.\n\nIk maakte een ASP.NET Core Web API met Entity Framework Core. SQL Server draaide bij mij in Docker. Het was even wennen dat je niet zelf tabellen maakt, maar klassen schrijft en daar met een migratie tabellen van laat maken. De eerste keer dat dotnet ef database update gewoon werkte, was best een fijn moment.\n\nDaarna bouwde ik voor projecten en blogposts de vijf CRUD-routes: alles ophalen, één ophalen, toevoegen, wijzigen en verwijderen. Ik leerde ook waarom je beter DTO's teruggeeft dan je entiteiten zelf, en waarom de logica in een service hoort en niet in de controller.\n\nWat ik meeneem: eerst goed nadenken over je structuur scheelt later veel zoeken." },
                new Blogpost { Titel = "Wie mag wat?", Publicatiedatum = new DateTime(2026, 11, 25),
                    Inhoud = "In opdracht 4 werd mijn API pas echt een website met gebruikers. Tot dan toe kon iedereen alles aanpassen, ook projecten verwijderen. Dat moest anders.\n\nIk voegde ASP.NET Core Identity toe. Je logt in met je e-mailadres en daarna onthoudt een cookie wie je bent. Er zijn drie rollen: Gast, Editor en Admin. Iedereen mag lezen, maar alleen een Editor of Admin mag toevoegen, wijzigen en verwijderen. Dat regel ik met één policy, CanEdit.\n\nHet lastigste vond ik het verschil tussen 401 en 403. Bij 401 weet de API niet wie je bent, bij 403 weet hij het wel maar mag je het niet. Om zeker te weten dat dit klopt, schreef ik xUnit-tests die het voor elke route controleren, ook voor een gewone gebruiker.\n\nOok leerde ik dat wachtwoorden nooit in je code horen. De Editor en Admin worden aangemaakt met gegevens uit user-secrets, dus er staat niets in GitHub." },
                new Blogpost { Titel = "Van HTML naar React", Publicatiedatum = new DateTime(2026, 11, 30),
                    Inhoud = "Voor opdracht 5 kwam alles samen. Mijn portfolio uit opdracht 1 en 2 werd een React-app die zijn inhoud uit mijn eigen API haalt.\n\nIk begon met Vite en React Router, zodat elke pagina een eigen adres heeft, zoals /projects en /blogposts/3. Alle verzoeken naar de API lopen via één bestand, client.js. Zo hoef ik foutafhandeling en de cookie maar op één plek te regelen.\n\nInloggen was het moeilijkste deel. De cookie werd eerst niet meegestuurd, totdat ik leerde dat je credentials: include nodig hebt en dat de Vite-proxy ervoor zorgt dat de browser denkt dat alles van dezelfde site komt. Met een AuthContext weet de hele app wie er ingelogd is. Alleen een Editor of Admin ziet daardoor de knoppen om iets aan te passen.\n\nWat ik er leuk aan vond: mijn oude onderdelen, zoals het weer in Den Haag en het contactformulier, konden gewoon mee als React-componenten." },
                new Blogpost { Titel = "Mijn portfolio staat live", Publicatiedatum = new DateTime(2026, 12, 6),
                    Inhoud = "De laatste stap was mijn site echt online zetten. Voor opdracht 6 zette ik de frontend, de API en de database in Docker-containers, en met Docker Compose start ik alles in één keer.\n\nDaarna kwam Azure, en dat ging niet in één keer goed. Mijn studentenabonnement mocht niet in West Europe, dus koos ik Germany West Central. Daar was weer geen plek voor een SQL-database, en die staat nu in France Central. De Nginx-container wilde eerst niet starten door rechten op een bestand, en later vond hij de API niet.\n\nIk bouwde een pipeline in GitHub Actions met drie stappen: testen, images bouwen en publiceren. Bij elke push gaat de nieuwe versie nu vanzelf live. Toen ik CSRF-beveiliging toevoegde, faalden ineens 43 tests. Uiteindelijk heb ik daar een eigen filter voor geschreven, en toen was alles weer groen.\n\nIk heb vooral geleerd om rustig foutmeldingen te lezen. Bijna elke fout vertelde precies wat er mis was." },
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
