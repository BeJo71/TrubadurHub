using System;
using System.Threading;
using System.Threading.Tasks;
using Application.DTOs;
using Application.Services;
using Application.Interfaces;
using FluentAssertions;
using NSubstitute;
using Xunit;

namespace Tests.Unit.Gigs
{
    public class GigServiceTests
    {
        [Fact]
        public async Task CreateAsync_ShouldThrow_When_DateInPast()
        {
            // Arrange
            var repo = Substitute.For<IGigRepository>();
            var sut = new GigService(repo);

            var dto = new GigCreateDto(
                DateUtc: DateTime.UtcNow.AddDays(-1),
                Venue: "Puben",
                City: "Göteborg",
                Description: "Akustiskt set"
            );

            // Act
            Func<Task> act = () => sut.CreateAsync(dto, CancellationToken.None);

            // Assert
            await act.Should().ThrowAsync<ArgumentException>()
                     .WithMessage("Date must be in the future");
        }

        [Fact]
        public async Task UpcomingAsync_ReturnsOnlyFutureGigs_InAscendingOrder()
        {
            // Arrange
            var repo = Substitute.For<IGigRepository>();
            var sut = new Application.Services.GigService(repo);

            var now = DateTime.UtcNow;

            var past = new Domain.Gig(now.AddDays(-1), "Old Pub", "GBG", "Past");
            var soon = new Domain.Gig(now.AddDays(1), "New Pub", "GBG", "Soon");
            var later = new Domain.Gig(now.AddDays(10), "Stage", "STHLM", "Later");

            // Repo returnerar blandade gigs (inkl. historiska)
            repo.GetUpcomingAsync(Arg.Any<DateTime>(), Arg.Any<CancellationToken>())
                .Returns(Task.FromResult<IReadOnlyList<Domain.Gig>>(new[] { past, later, soon }));

            // Act
            var result = await sut.UpcomingAsync(CancellationToken.None);

            // Assert – endast framtida och sorterade stigande
            result.Should().HaveCount(2);
            result.Select(g => g.DateUtc).Should().BeInAscendingOrder();
            result.Should().Contain(soon);
            result.Should().Contain(later);
            result.Should().NotContain(past);
        }

        [Fact]
        public async Task CreateAsync_ShouldCall_AddAsync_Once_WithMappedGig()
        {
            // Arrange
            var repo = Substitute.For<IGigRepository>();
            var sut = new Application.Services.GigService(repo);

            var dto = new Application.DTOs.GigCreateDto(
                DateUtc: DateTime.UtcNow.AddDays(3),
                Venue: "Puben",
                City: "Göteborg",
                Description: "Akustiskt set"
            );

            // Act
            await sut.CreateAsync(dto, CancellationToken.None);

            // Assert
            await repo.Received(1).AddAsync(
                Arg.Is<Domain.Gig>(g =>
                    g.DateUtc == dto.DateUtc &&
                    g.Venue == dto.Venue &&
                    g.City == dto.City &&
                    g.Description == dto.Description),
                Arg.Any<CancellationToken>());
        }

        [Theory]
        [InlineData(null)]
        [InlineData("")]
        [InlineData("   ")]
        public async Task CreateAsync_ShouldThrow_When_VenueMissing(string? badVenue)
        {
            var repo = Substitute.For<IGigRepository>();
            var sut = new Application.Services.GigService(repo);

            var dto = new Application.DTOs.GigCreateDto(
                DateUtc: DateTime.UtcNow.AddDays(2),
                Venue: badVenue!,
                City: "Göteborg",
                Description: "Set"
            );

            Func<Task> act = () => sut.CreateAsync(dto, CancellationToken.None);

            await act.Should().ThrowAsync<ArgumentException>()
                     .WithMessage("*Venue*");
        }

        [Theory]
        [InlineData(null)]
        [InlineData("")]
        [InlineData("   ")]
        public async Task CreateAsync_ShouldThrow_When_CityMissing(string? badCity)
        {
            var repo = Substitute.For<IGigRepository>();
            var sut = new Application.Services.GigService(repo);

            var dto = new Application.DTOs.GigCreateDto(
                DateUtc: DateTime.UtcNow.AddDays(2),
                Venue: "Puben",
                City: badCity!,
                Description: "Set"
            );

            Func<Task> act = () => sut.CreateAsync(dto, CancellationToken.None);

            await act.Should().ThrowAsync<ArgumentException>()
                     .WithMessage("*City*");
        }

        [Fact]
        public async Task CreateAsync_ShouldThrow_When_DescriptionTooLong()
        {
            var repo = Substitute.For<IGigRepository>();
            var sut = new Application.Services.GigService(repo);

            var dto = new Application.DTOs.GigCreateDto(
                DateUtc: DateTime.UtcNow.AddDays(5),
                Venue: "Puben",
                City: "Göteborg",
                Description: new string('x', 501)
            );

            Func<Task> act = () => sut.CreateAsync(dto, CancellationToken.None);

            await act.Should().ThrowAsync<ArgumentException>()
                     .WithMessage("*Description*");
        }

        [Fact]
        public async Task DeleteAsync_ShouldThrow_When_GigNotFound()
        {
            // Arrange
            var repo = Substitute.For<IGigRepository>();
            repo.GetByIdAsync(123, Arg.Any<CancellationToken>()).Returns((Domain.Gig?)null);
            var sut = new Application.Services.GigService(repo);

            // Act
            Func<Task> act = () => sut.DeleteAsync(123, CancellationToken.None);

            // Assert
            await act.Should().ThrowAsync<KeyNotFoundException>()
                     .WithMessage("Gig 123 not found");
        }

        [Fact]
        public async Task DeleteAsync_ShouldCall_RepoDelete_When_GigExists()
        {
            // Arrange
            var repo = Substitute.For<IGigRepository>();
            var existing = new Domain.Gig(DateTime.UtcNow.AddDays(5), "Puben", "Göteborg", "Set");
            repo.GetByIdAsync(5, Arg.Any<CancellationToken>()).Returns(existing);
            var sut = new Application.Services.GigService(repo);

            // Act
            await sut.DeleteAsync(5, CancellationToken.None);

            // Assert
            await repo.Received(1).DeleteAsync(5, Arg.Any<CancellationToken>());
        }

        [Fact]
        public async Task UpdateAsync_ShouldThrow_When_GigNotFound()
        {
            var repo = Substitute.For<IGigRepository>();
            repo.GetByIdAsync(42, Arg.Any<CancellationToken>()).Returns((Domain.Gig?)null);
            var sut = new Application.Services.GigService(repo);

            Func<Task> act = () => sut.UpdateAsync(42,
                new Application.DTOs.GigCreateDto(DateTime.UtcNow.AddDays(2), "V", "C", "D"),
                CancellationToken.None);

            await act.Should().ThrowAsync<KeyNotFoundException>()
                     .WithMessage("Gig 42 not found");
        }

        [Fact]
        public async Task UpdateAsync_ShouldThrow_When_DateInPast()
        {
            var repo = Substitute.For<IGigRepository>();
            repo.GetByIdAsync(5, Arg.Any<CancellationToken>())
                .Returns(new Domain.Gig(DateTime.UtcNow.AddDays(3), "Old", "GBG", "X"));
            var sut = new Application.Services.GigService(repo);

            var dto = new Application.DTOs.GigCreateDto(DateTime.UtcNow.AddDays(-1), "New", "STHLM", "Y");

            Func<Task> act = () => sut.UpdateAsync(5, dto, CancellationToken.None);

            await act.Should().ThrowAsync<ArgumentException>()
                     .WithMessage("Date must be in the future");
        }

        [Fact]
        public async Task UpdateAsync_ShouldMap_And_Call_UpdateAsync()
        {
            var existing = new Domain.Gig(DateTime.UtcNow.AddDays(3), "Old", "GBG", "X");
            
            typeof(Domain.Gig).GetProperty("Id")?.SetValue(existing, 5);

            var repo = Substitute.For<IGigRepository>();
            repo.GetByIdAsync(5, Arg.Any<CancellationToken>()).Returns(existing);
            var sut = new Application.Services.GigService(repo);

            var dto = new Application.DTOs.GigCreateDto(DateTime.UtcNow.AddDays(10), "New", "STHLM", "Y");

            await sut.UpdateAsync(5, dto, CancellationToken.None);

            await repo.Received(1).UpdateAsync(
                Arg.Is<Domain.Gig>(g =>
                    g.DateUtc == dto.DateUtc &&
                    g.Venue == dto.Venue &&
                    g.City == dto.City &&
                    g.Description == dto.Description),
                Arg.Any<CancellationToken>());
        }


    }
}
