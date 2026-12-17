using System.Net;
using System.Net.Http.Json;
using Labbportalen.Application;
using Labbportalen.Domain;
using Xunit;

namespace Labbportalen.IntegrationTests;

public class AdminInstrumentTests
{
    [Fact]
    public async Task AdminCanCreateUpdateAndRetireWithoutLosingHistory()
    {
        using var factory = new TestApi();
        using var client = factory.CreateClient();

        await CatalogTests.LoginAsync(
            client, "forskare@labb.example");

        var instruments =
            await client.GetFromJsonAsync<List<InstrumentDto>>(
                "/api/instruments");

        Assert.NotNull(instruments);

        var old = instruments.Single(i => i.Name == "Mikroskop");

        var slots = await client.GetFromJsonAsync<List<SlotDto>>(
            $"/api/instruments/{old.Id}/availability");

        Assert.NotNull(slots);
        var slot = slots.First();

        var booked = await client.PostAsJsonAsync(
            "/api/bookings", new
            {
                InstrumentId = old.Id,
                Start = slot.Start,
                End = slot.End
            });

        Assert.Equal(HttpStatusCode.Created, booked.StatusCode);

        var originalBooking =
            await booked.Content.ReadFromJsonAsync<BookingDto>();

        Assert.NotNull(originalBooking);

        await CatalogTests.LoginAsync(
            client, "admin@labb.example");

        var create = await client.PostAsJsonAsync(
            "/api/admin/instruments", new
            {
                Name = "Digitalt mikroskop",
                Description = "Nytt instrument",
                LaboratoryId = old.LaboratoryId,
                RequiresApproval = true
            });

        Assert.Equal(HttpStatusCode.Created, create.StatusCode);

        var created = await create.Content
            .ReadFromJsonAsync<AdminInstrumentResult>();

        Assert.NotNull(created);
        Assert.NotNull(created.InstrumentId);

        var newId = created.InstrumentId.Value;

        Assert.NotEqual(old.Id, newId);

        var update = await client.PutAsJsonAsync(
            $"/api/admin/instruments/{newId}", new
            {
                Name = "Digitalt mikroskop",
                Description = "Uppdaterad beskrivning",
                LaboratoryId = old.LaboratoryId,
                RequiresApproval = true
            });

        Assert.Equal(HttpStatusCode.NoContent, update.StatusCode);

        var retire = await client.PatchAsync(
            $"/api/admin/instruments/{old.Id}/retire", null);

        Assert.Equal(HttpStatusCode.NoContent, retire.StatusCode);

        var all = await client.GetFromJsonAsync<List<InstrumentDto>>(
            "/api/instruments");

        Assert.NotNull(all);

        Assert.Equal(InstrumentStatus.Retired,
            all.Single(i => i.Id == old.Id).Status);

        var replacement = all.Single(i => i.Id == newId);

        Assert.Equal("Uppdaterad beskrivning", replacement.Description);
        Assert.True(replacement.RequiresApproval);

        await CatalogTests.LoginAsync(
            client, "forskare@labb.example");

        var own = await client.GetFromJsonAsync<List<BookingDto>>(
            "/api/bookings/my");

        Assert.NotNull(own);

        Assert.Contains(own,
            b => b.Id == originalBooking.Id &&
                 b.InstrumentId == old.Id);

        var current =
            await client.GetFromJsonAsync<List<InstrumentDto>>(
                "/api/instruments");

        Assert.NotNull(current);

        Assert.DoesNotContain(current, i => i.Id == old.Id);

        Assert.False(current.Single(i => i.Id == newId).CanBook);

        var newSlots = await client.GetFromJsonAsync<List<SlotDto>>(
            $"/api/instruments/{newId}/availability");

        Assert.NotNull(newSlots);
        var newSlot = newSlots.First();

        var denied = await client.PostAsJsonAsync(
            "/api/bookings", new
            {
                InstrumentId = newId,
                Start = newSlot.Start,
                End = newSlot.End
            });

        Assert.Equal(HttpStatusCode.Forbidden, denied.StatusCode);
    }

    [Fact]
    public async Task AdminCannotCreateInstrumentWithoutLaboratory()
    {
        using var factory = new TestApi();
        using var client = factory.CreateClient();

        await CatalogTests.LoginAsync(
            client, "admin@labb.example");

        var response = await client.PostAsJsonAsync(
            "/api/admin/instruments", new
            {
                Name = "Testinstrument",
                Description = "Test",
                LaboratoryId = 999999,
                RequiresApproval = true
            });

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Theory]
    [InlineData("forskare@labb.example")]
    [InlineData("labbchef@labb.example")]
    public async Task NonAdminsCannotManageInstruments(string email)
    {
        using var factory = new TestApi();
        using var client = factory.CreateClient();

        await CatalogTests.LoginAsync(client, email);

        var response = await client.PostAsJsonAsync(
            "/api/admin/instruments", new
            {
                Name = "Testinstrument",
                Description = "Test",
                LaboratoryId = 1,
                RequiresApproval = false
            });

        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);

        var retire = await client.PatchAsync(
            "/api/admin/instruments/1/retire", null);

        Assert.Equal(HttpStatusCode.Forbidden, retire.StatusCode);
    }
}
