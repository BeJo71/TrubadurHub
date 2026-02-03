
using Application.DTOs;
using Application.Interfaces;
using Application.Services;
using Domain;
using Domain.Models;
using FluentAssertions;
using NSubstitute;
using Xunit;

public class BookingServiceTests
{
    [Fact]
    public async Task CreateAsync_Throws_When_PastDate()
    {
        var repo = Substitute.For<IBookingRepository>();
        var note = Substitute.For<IBookingNotifier>();
        var sut = new BookingService(repo, note);

        var dto = new BookingCreateDto("Anna", "anna@mail.com", "hej", DateTime.UtcNow.AddDays(-1));

        Func<Task> act = () => sut.CreateAsync(dto, CancellationToken.None);
        await act.Should().ThrowAsync<ArgumentException>().WithMessage("*future*");
    }



    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("bad")]
    [InlineData("bad@")]
    public async Task CreateAsync_Throws_When_InvalidEmail(string email)
    {
        var sut = new BookingService(Substitute.For<IBookingRepository>(), Substitute.For<IBookingNotifier>());
        var dto = new BookingCreateDto("Anna", email!, "hej", DateTime.UtcNow.AddDays(2));

        Func<Task> act = () => sut.CreateAsync(dto, CancellationToken.None);
        await act.Should().ThrowAsync<ArgumentException>().WithMessage("*Email*");
    }

    [Fact]
    public async Task CreateAsync_Adds_And_Notifies()
    {
        var repo = Substitute.For<IBookingRepository>();
        var note = Substitute.For<IBookingNotifier>();
        var sut = new BookingService(repo, note);

        var dto = new BookingCreateDto("Anna", "anna@mail.com", "hej", DateTime.UtcNow.AddDays(3));
        await sut.CreateAsync(dto, CancellationToken.None);

        await repo.Received(1).AddAsync(Arg.Is<BookingRequest>(r =>
            r.ContactName == "Anna" && r.Email == "anna@mail.com" && r.Message == "hej"), Arg.Any<CancellationToken>());

        await note.Received(1).SendAsync(Arg.Any<string>(), Arg.Any<string>(), Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task MarkHandled_Throws_When_NotFound()
    {
        var repo = Substitute.For<IBookingRepository>();
        repo.GetByIdAsync(5, Arg.Any<CancellationToken>()).Returns((BookingRequest?)null);
        var sut = new BookingService(repo, Substitute.For<IBookingNotifier>());

        Func<Task> act = () => sut.MarkHandledAsync(5, CancellationToken.None);
        await act.Should().ThrowAsync<KeyNotFoundException>().WithMessage("*5*");
    }
}
