using System;
using System.Net.Mail;
using System.Threading;
using System.Threading.Tasks;
using Application.Interfaces;
using FluentAssertions;
using Infrastructure;
using Microsoft.Extensions.Options;
using NSubstitute;
using Xunit;


public class SmtpBookingNotifierTests
{
    [Fact]
    public async Task SendAsync_ShouldCreateMessage_AndCallClientSend()
    {
       
        var settings = new EmailSettings
        {
            Host = "smtp.test",
            Port = 587,
            EnableSsl = true,
            User = "u",
            Password = "p",
            From = "from@test.com",
            To = "to@test.com"
        };
        var options = Options.Create(settings);

        var fakeClient = Substitute.For<ISmtpClient>();
        var fakeFactory = Substitute.For<ISmtpClientFactory>();
        fakeFactory.Create().Returns(fakeClient);

        var sut = new SmtpBookingNotifier(options, fakeFactory);

        // Act
        await sut.SendAsync("Subj", "Body", CancellationToken.None);

        // Assert
        fakeFactory.Received(1).Create();
        fakeClient.Received(1).Send(Arg.Is<MailMessage>(m =>
            m.From.Address == "from@test.com" &&
            m.To[0].Address == "to@test.com" &&
            m.Subject == "Subj" &&
            m.Body == "Body"
        ));
        fakeClient.Received(1).Dispose(); // via using-blocket
    }

    [Fact]
    public async Task SendAsync_ShouldBubbleExceptions_FromClient()
    {
        var settings = Options.Create(new EmailSettings { From = "a@a", To = "b@b" });
        var fakeClient = Substitute.For<ISmtpClient>();
        fakeClient.When(c => c.Send(Arg.Any<MailMessage>())).Do(_ => { throw new SmtpException("fail"); });
        var fakeFactory = Substitute.For<ISmtpClientFactory>();
        fakeFactory.Create().Returns(fakeClient);

        var sut = new SmtpBookingNotifier(settings, fakeFactory);

        var act = () => sut.SendAsync("s", "b", CancellationToken.None);
        object value = await act.Should().ThrowAsync<SmtpException>();
    }
}
