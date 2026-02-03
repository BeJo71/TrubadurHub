using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

    namespace Application.DTOs
    {
        public record BookingCreateDto(string ContactName, string Email, string Message, DateTime RequestedDateUtc);
        public record BookingDto(int Id, string ContactName, string Email, string Message, DateTime RequestedDateUtc, bool IsHandled);
    }

