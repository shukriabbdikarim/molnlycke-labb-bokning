using System.Net;
using System.Net.Http.Json;
using Labbportalen.Application;
using Xunit;

namespace Labbportalen.IntegrationTests;

public class BookingTests
{
    private static async Task<InstrumentDto> InstrumentAsync(
        HttpClient client, string name)
    {
        var items = await client.GetFromJsonAsync<List<InstrumentDto>>(
            "/api/instruments");

        Assert.NotNull(items);
        return items.Single(item => item.Name == name);
    }

    private static async Task<SlotDto> SlotAsync(
        HttpClient client, int instrumentId)
    {
        var slots = await client.GetFromJsonAsync<List<SlotDto>>(
            $"/api/instruments/{instrumentId}/availability");

        Assert.NotNull(slots);
        return slots.First();
    }

    private static Task<HttpResponseMessage> BookAsync(
        HttpClient client,
        int instrumentId,
        DateTimeOffset start,
        DateTimeOffset end)
    {
        return client.PostAsJsonAsync("/api/bookings", new
        {
            InstrumentId = instrumentId,
            Start = start,
            End = end
        });
    }

    [Theory]
    [InlineData("Mikroskop", "Confirmed")]
    [InlineData("Centrifug", "Pending")]
    public async Task ValidBookingIsSaved(
        string name, string expectedStatus)
    {
        using var factory = new TestApi();
        using var client = factory.CreateClient();

        await CatalogTests.LoginAsync(
            client, "forskare@labb.example");

        var instrument = await InstrumentAsync(client, name);
        var slot = await SlotAsync(client, instrument.Id);

        var response = await BookAsync(
            client, instrument.Id, slot.Start, slot.End);

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);

        var booking =
            await response.Content.ReadFromJsonAsync<BookingDto>();

        Assert.NotNull(booking);
        Assert.True(booking.Id > 0);
        Assert.Equal(expectedStatus, booking.Status);
    }

    [Fact]
    public async Task OverlappingBookingIsRejected()
    {
        using var factory = new TestApi();
        using var client = factory.CreateClient();

        await CatalogTests.LoginAsync(
            client, "forskare@labb.example");

        var instrument = await InstrumentAsync(client, "Mikroskop");
        var slot = await SlotAsync(client, instrument.Id);

        var first = await BookAsync(
            client, instrument.Id, slot.Start, slot.End);

        Assert.Equal(HttpStatusCode.Created, first.StatusCode);

        var second = await BookAsync(
            client, instrument.Id, slot.Start, slot.End);

        Assert.Equal(HttpStatusCode.Conflict, second.StatusCode);

        var remaining = await client.GetFromJsonAsync<List<SlotDto>>(
            $"/api/instruments/{instrument.Id}/availability");

        Assert.NotNull(remaining);
        Assert.DoesNotContain(remaining, x => x.Start == slot.Start);
    }

    [Theory]
    [InlineData("duration")]
    [InlineData("horizon")]
    [InlineData("minutes")]
    public async Task InvalidTimeIsRejected(string rule)
    {
        using var factory = new TestApi();
        using var client = factory.CreateClient();

        await CatalogTests.LoginAsync(
            client, "forskare@labb.example");

        var instrument = await InstrumentAsync(client, "Mikroskop");
        var slot = await SlotAsync(client, instrument.Id);

        var start = slot.Start;
        var end = slot.End;

        if (rule == "duration")
            end = start.AddHours(5);

        if (rule == "horizon")
        {
            start = start.AddDays(15);
            end = end.AddDays(15);
        }

        if (rule == "minutes")
        {
            start = start.AddMinutes(30);
            end = end.AddMinutes(30);
        }

        var response = await BookAsync(
            client, instrument.Id, start, end);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task MissingTrainingIsRejected()
    {
        using var factory = new TestApi();
        using var client = factory.CreateClient();

        await CatalogTests.LoginAsync(
            client, "forskare@labb.example");

        var instrument = await InstrumentAsync(
            client, "Spektrofotometer");

        var slot = await SlotAsync(client, instrument.Id);

        var response = await BookAsync(
            client, instrument.Id, slot.Start, slot.End);

        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
    }

    [Fact]
    public async Task OutOfServiceInstrumentIsRejected()
    {
        using var factory = new TestApi();
        using var client = factory.CreateClient();

        await CatalogTests.LoginAsync(
            client, "forskare@labb.example");

        var instrument = await InstrumentAsync(
            client, "Laboratorievåg");

        var active = await InstrumentAsync(client, "Mikroskop");
        var slot = await SlotAsync(client, active.Id);

        var response = await BookAsync(
            client, instrument.Id, slot.Start, slot.End);

        Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);
    }

    [Theory]
    [InlineData("labbchef@labb.example")]
    [InlineData("admin@labb.example")]
    public async Task OtherRolesCannotCreateBookings(string email)
    {
        using var factory = new TestApi();
        using var client = factory.CreateClient();

        await CatalogTests.LoginAsync(
            client, "forskare@labb.example");

        var instrument = await InstrumentAsync(client, "Mikroskop");
        var slot = await SlotAsync(client, instrument.Id);

        await CatalogTests.LoginAsync(client, email);

        var response = await BookAsync(
            client, instrument.Id, slot.Start, slot.End);

        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
    }
}
