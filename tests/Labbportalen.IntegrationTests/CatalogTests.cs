using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using Labbportalen.Api;
using Labbportalen.Application;
using Xunit;

namespace Labbportalen.IntegrationTests;

public class CatalogTests
{
    internal static async Task LoginAsync(
        HttpClient client, string email)
    {
        var response = await client.PostAsJsonAsync(
            "/api/auth/login",
            new LoginRequest
            {
                Email = email,
                Password = "Demo!Labb2026"
            });

        response.EnsureSuccessStatusCode();

        var login = await response.Content
            .ReadFromJsonAsync<LoginResponse>();

        Assert.NotNull(login);

        client.DefaultRequestHeaders.Authorization =
            new AuthenticationHeaderValue("Bearer", login.Token);
    }

    [Fact]
    public async Task ResearcherSeesTrainingAndStatus()
    {
        using var factory = new TestApi();
        using var client = factory.CreateClient();

        await LoginAsync(client, "forskare@labb.example");

        var instruments = await client.GetFromJsonAsync<List<InstrumentDto>>(
            "/api/instruments");

        Assert.NotNull(instruments);
        Assert.Equal(4, instruments.Count);

        Assert.Contains(instruments, i =>
            i.Name == "Mikroskop" && i.CanBook);

        Assert.Contains(instruments, i =>
            i.Status == "OutOfService" && !i.CanBook);

        Assert.Contains(instruments, i =>
            i.Name == "Spektrofotometer" &&
            i.HasTraining == false);
    }

    [Fact]
    public async Task FilterReturnsOnlySelectedLaboratory()
    {
        using var factory = new TestApi();
        using var client = factory.CreateClient();

        await LoginAsync(client, "forskare@labb.example");

        var labs = await client.GetFromJsonAsync<List<LaboratoryDto>>(
            "/api/laboratories");

        Assert.NotNull(labs);

        var lab = labs.Single(l => l.Name == "Materiallabb");

        var instruments = await client.GetFromJsonAsync<List<InstrumentDto>>(
            $"/api/instruments?laboratoryId={lab.Id}");

        Assert.NotNull(instruments);
        Assert.NotEmpty(instruments);

        Assert.All(instruments, i =>
            Assert.Equal(lab.Id, i.LaboratoryId));
    }

    [Fact]
    public async Task LabManagerCannotAccessOtherLaboratory()
    {
        using var factory = new TestApi();
        using var client = factory.CreateClient();

        await LoginAsync(client, "admin@labb.example");

        var all = await client.GetFromJsonAsync<List<InstrumentDto>>(
            "/api/instruments");

        Assert.NotNull(all);

        var foreign = all.Single(i => i.LaboratoryName == "Kemilabb");

        await LoginAsync(client, "labbchef@labb.example");

        var own = await client.GetFromJsonAsync<List<InstrumentDto>>(
            "/api/instruments");

        Assert.NotNull(own);
        Assert.NotEmpty(own);

        Assert.All(own, i =>
            Assert.Equal("Materiallabb", i.LaboratoryName));

        var response = await client.GetAsync(
            $"/api/instruments/{foreign.Id}");

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);

        var filter = await client.GetAsync(
            $"/api/instruments?laboratoryId={foreign.LaboratoryId}");

        Assert.Equal(HttpStatusCode.NotFound, filter.StatusCode);
    }
}

