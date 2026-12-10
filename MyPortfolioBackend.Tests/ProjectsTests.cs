using System.Net;
using System.Net.Http.Json;
using MyPortfolioBackend.Dtos;
using MyPortfolioBackend.Entities;

namespace MyPortfolioBackend.Tests;

public class ProjectsTests : IClassFixture<TestFactory>
{
    private readonly TestFactory _factory;

    public ProjectsTests(TestFactory factory)
    {
        _factory = factory;
    }

    private Project VoegProjectToe()
    {
        using var db = _factory.MaakDb();
        var project = new Project
        {
            Titel = "Bestaand project",
            Beschrijving = "Test",
            Categorie = "Web",
            GitHubUrl = "https://github.com/test",
            Datum = new DateTime(2026, 1, 1)
        };
        db.Projects.Add(project);
        db.SaveChanges();
        return project;
    }

    private static CreateProjectDto NieuwProject() => new()
    {
        Titel = "Nieuw project",
        Beschrijving = "Beschrijving",
        Categorie = "Backend",
        GitHubUrl = "https://github.com/nieuw",
        Datum = new DateTime(2026, 2, 1)
    };

    [Fact]
    public async Task GetAll_ZonderLogin_Geeft200MetProjecten()
    {
        var project = VoegProjectToe();
        var client = _factory.CreateClient();

        var response = await client.GetAsync("/api/projects");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var projecten = await response.Content.ReadFromJsonAsync<List<ProjectDto>>();
        Assert.Contains(projecten!, p => p.Id == project.Id);
    }

    [Fact]
    public async Task GetById_BestaandId_Geeft200MetJuisteProject()
    {
        var project = VoegProjectToe();
        var client = _factory.CreateClient();

        var response = await client.GetAsync($"/api/projects/{project.Id}");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var resultaat = await response.Content.ReadFromJsonAsync<ProjectDto>();
        Assert.Equal("Bestaand project", resultaat!.Titel);
    }

    [Fact]
    public async Task GetById_OnbekendId_Geeft404()
    {
        var client = _factory.CreateClient();

        var response = await client.GetAsync("/api/projects/99999");

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task Post_ZonderLogin_Geeft401EnSlaatNietsOp()
    {
        var client = _factory.CreateClient();
        using var db = _factory.MaakDb();
        var aantalVoor = db.Projects.Count();

        var response = await client.PostAsJsonAsync("/api/projects", NieuwProject());

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
        Assert.Equal(aantalVoor, db.Projects.Count());
    }

    [Fact]
    public async Task Post_AlsGast_Geeft403EnSlaatNietsOp()
    {
        var client = await _factory.LoginAlsGastAsync();
        using var db = _factory.MaakDb();
        var aantalVoor = db.Projects.Count();

        var response = await client.PostAsJsonAsync("/api/projects", NieuwProject());

        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
        Assert.Equal(aantalVoor, db.Projects.Count());
    }

    [Theory]
    [InlineData("editor@test.nl")]
    [InlineData("admin@test.nl")]
    public async Task Post_AlsEditorOfAdmin_Geeft201EnSlaatOp(string email)
    {
        var client = await _factory.LoginAlsAsync(email);

        var response = await client.PostAsJsonAsync("/api/projects", NieuwProject());

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        var aangemaakt = await response.Content.ReadFromJsonAsync<ProjectDto>();
        Assert.Equal("Nieuw project", aangemaakt!.Titel);

        using var db = _factory.MaakDb();
        Assert.NotNull(db.Projects.Find(aangemaakt.Id));
    }

    [Fact]
    public async Task Post_OngeldigeInvoer_Geeft400()
    {
        var client = await _factory.LoginAlsAsync("editor@test.nl");
        var ongeldig = NieuwProject();
        ongeldig.Titel = "";

        var response = await client.PostAsJsonAsync("/api/projects", ongeldig);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Theory]
    [InlineData("editor@test.nl")]
    [InlineData("admin@test.nl")]
    public async Task Put_AlsEditorOfAdmin_Geeft200EnWijzigtProject(string email)
    {
        var project = VoegProjectToe();
        var client = await _factory.LoginAlsAsync(email);
        var wijziging = NieuwProject();
        wijziging.Titel = "Gewijzigde titel";

        var response = await client.PutAsJsonAsync($"/api/projects/{project.Id}", wijziging);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var resultaat = await response.Content.ReadFromJsonAsync<ProjectDto>();
        Assert.Equal("Gewijzigde titel", resultaat!.Titel);

        using var db = _factory.MaakDb();
        Assert.Equal("Gewijzigde titel", db.Projects.Find(project.Id)!.Titel);
    }

    [Fact]
    public async Task Put_ZonderLogin_Geeft401EnWijzigtNiets()
    {
        var project = VoegProjectToe();
        var client = _factory.CreateClient();
        var wijziging = NieuwProject();
        wijziging.Titel = "Mag niet";

        var response = await client.PutAsJsonAsync($"/api/projects/{project.Id}", wijziging);

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
        using var db = _factory.MaakDb();
        Assert.Equal("Bestaand project", db.Projects.Find(project.Id)!.Titel);
    }

    [Fact]
    public async Task Put_AlsGast_Geeft403EnWijzigtNiets()
    {
        var project = VoegProjectToe();
        var client = await _factory.LoginAlsGastAsync();
        var wijziging = NieuwProject();
        wijziging.Titel = "Mag niet";

        var response = await client.PutAsJsonAsync($"/api/projects/{project.Id}", wijziging);

        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
        using var db = _factory.MaakDb();
        Assert.Equal("Bestaand project", db.Projects.Find(project.Id)!.Titel);
    }

    [Fact]
    public async Task Put_OnbekendId_Geeft404()
    {
        var client = await _factory.LoginAlsAsync("editor@test.nl");

        var response = await client.PutAsJsonAsync("/api/projects/99999", NieuwProject());

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Theory]
    [InlineData("editor@test.nl")]
    [InlineData("admin@test.nl")]
    public async Task Delete_AlsEditorOfAdmin_Geeft204EnVerwijdertProject(string email)
    {
        var project = VoegProjectToe();
        var client = await _factory.LoginAlsAsync(email);

        var response = await client.DeleteAsync($"/api/projects/{project.Id}");

        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
        using var db = _factory.MaakDb();
        Assert.Null(db.Projects.Find(project.Id));
    }

    [Fact]
    public async Task Delete_ZonderLogin_Geeft401EnVerwijdertNiets()
    {
        var project = VoegProjectToe();
        var client = _factory.CreateClient();

        var response = await client.DeleteAsync($"/api/projects/{project.Id}");

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
        using var db = _factory.MaakDb();
        Assert.NotNull(db.Projects.Find(project.Id));
    }

    [Fact]
    public async Task Delete_AlsGast_Geeft403EnVerwijdertNiets()
    {
        var project = VoegProjectToe();
        var client = await _factory.LoginAlsGastAsync();

        var response = await client.DeleteAsync($"/api/projects/{project.Id}");

        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
        using var db = _factory.MaakDb();
        Assert.NotNull(db.Projects.Find(project.Id));
    }

    [Fact]
    public async Task Delete_OnbekendId_Geeft404()
    {
        var client = await _factory.LoginAlsAsync("editor@test.nl");

        var response = await client.DeleteAsync("/api/projects/99999");

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }
}
