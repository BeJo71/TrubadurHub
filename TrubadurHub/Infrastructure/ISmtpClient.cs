using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Net.Mail;

namespace Infrastructure
{
    public interface ISmtpClient : IDisposable
    {
        void Send(MailMessage message);
    }

    public sealed class SmtpClientAdapter : ISmtpClient
    {
        private readonly SmtpClient _client;
        public SmtpClientAdapter(string host, int port, bool enableSsl, string user, string password)
        {
            _client = new SmtpClient(host, port)
            {
                EnableSsl = enableSsl,
                Credentials = new System.Net.NetworkCredential(user, password)
            };
        }
        public void Send(MailMessage message) => _client.Send(message);
        public void Dispose() => _client.Dispose();
    }

    public interface ISmtpClientFactory
    {
        ISmtpClient Create();
    }

    public sealed class SmtpClientFactory : ISmtpClientFactory
    {
        private readonly EmailSettings _cfg;
        public SmtpClientFactory(EmailSettings cfg) => _cfg = cfg;
        public ISmtpClient Create() =>
            new SmtpClientAdapter(_cfg.Host, _cfg.Port, _cfg.EnableSsl, _cfg.User, _cfg.Password);
    }
}
