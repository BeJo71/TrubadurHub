using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Models
{
    public class BookingRequest
    {
        public int Id { get; private set; }
        public string ContactName { get; private set; } = "";
        public string Email { get; private set; } = "";
        public string Message { get; private set; } = "";
        public DateTime RequestedDateUtc { get; private set; }
        public bool IsHandled { get; private set; }

        public BookingRequest(string contactName, string email, string message, DateTime requestedDateUtc)
        {
            ContactName = contactName; Email = email; Message = message; RequestedDateUtc = requestedDateUtc;
        }
        public void MarkHandled() => IsHandled = true;
    }
}
