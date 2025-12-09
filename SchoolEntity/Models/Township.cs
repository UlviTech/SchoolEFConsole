using System;
using System.Collections.Generic;
using System.Text;

namespace SchoolEntity.Models
{
    internal class Township
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public string Name { get; set; } = null!;
        public Guid CityId { get; set; }
        public City City { get; set; } = null!;
        public ICollection<Street> Streets { get; set; } = new List<Street>();
    }
}
