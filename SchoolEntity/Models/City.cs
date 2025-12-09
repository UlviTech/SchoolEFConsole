using System;
using System.Collections.Generic;
using System.Text;

namespace SchoolEntity.Models
{
    internal class City
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public string Name { get; set; } = null!;
        public Guid CountryId { get; set; }
        public Country Country { get; set; } = null!;
        public ICollection<Township> Townships { get; set; } = new List<Township>();
    }
}
