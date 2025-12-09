using System;
using System.Collections.Generic;
using System.Text;

namespace SchoolEntity.Models
{
    internal class Country
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public string Name { get; set; } = null!;
        public ICollection<City> Cities { get; set; } = new List<City>();
    }
}
