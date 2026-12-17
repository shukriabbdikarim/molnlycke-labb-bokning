using Labbportalen.Domain;
using Xunit;

namespace Labbportalen.UnitTests;

public class BookingRulesTests
{
    private static readonly DateTimeOffset Now =
        new(2026, 1, 5, 7, 0, 0, TimeSpan.FromHours(1));

    private static readonly DateTimeOffset Start =
        new(2026, 1, 5, 8, 0, 0, TimeSpan.FromHours(1));

    [Theory]
    [InlineData(1)]
    [InlineData(2)]
    [InlineData(3)]
    [InlineData(4)]
    public void FullHoursUpToFourAreAccepted(int hours)
    {
        Assert.Null(BookingRules.Validate(
            Start, Start.AddHours(hours), Now));
    }

    [Fact]
    public void MoreThanFourHoursIsRejected()
    {
        Assert.NotNull(BookingRules.Validate(
            Start, Start.AddHours(5), Now));
    }

    [Fact]
    public void MoreThanTwoWeeksIsRejected()
    {
        Assert.NotNull(BookingRules.Validate(
            Start.AddDays(15),
            Start.AddDays(15).AddHours(1), Now));
    }

    [Fact]
    public void HalfHoursAreRejected()
    {
        Assert.NotNull(BookingRules.Validate(
            Start.AddMinutes(30),
            Start.AddHours(1).AddMinutes(30), Now));
    }

    [Fact]
    public void PastStartIsRejected()
    {
        Assert.NotNull(BookingRules.Validate(
            Now.AddHours(-2), Now.AddHours(-1), Now));
    }

    [Fact]
    public void EndBeforeStartIsRejected()
    {
        Assert.NotNull(BookingRules.Validate(
            Start, Start.AddHours(-1), Now));
    }
}
