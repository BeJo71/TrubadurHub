using System;

namespace Domain
{
    public class Gig
    {
        public int Id { get; private set; }
        public DateTime DateUtc { get; private set; }
        public string Venue { get; private set; } = null!;
        public string City { get; private set; } = null!;
        public string Description { get; private set; } = null!;
        public string? Address { get; private set; }

        
        private Gig() { }

       
        public Gig(
            DateTime dateUtc,
            string venue,
            string city,
            string? address,
            string description)
        {
            DateUtc = dateUtc;
            Venue = venue;
            City = city;
            Address = address;
            Description = description;
        }

        
        public Gig(
            DateTime dateUtc,
            string venue,
            string city,
            string description)
            : this(dateUtc, venue, city, address: null, description)
        {
        }

       
        public void Update(
            DateTime dateUtc,
            string venue,
            string city,
            string? address,
            string description)
        {
            DateUtc = dateUtc;
            Venue = venue;
            City = city;
            Address = address;
            Description = description;
        }

        
        public void Update(
            DateTime dateUtc,
            string venue,
            string city,
            string description)
        {
            Update(dateUtc, venue, city, address: null, description);
        }
    }
}
