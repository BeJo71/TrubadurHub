using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.DTOs
{
    public record GigCreateDto(
        System.DateTime DateUtc,
        string Venue,
        string City,
        string Description
    );
}
