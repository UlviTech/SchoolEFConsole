using System;
using System.Collections.Generic;
using System.Text;

namespace SchoolEntity.Models
{
    internal class School
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public string Name { get; set; } = null!;
        public Guid StreetId { get; set; }
        public Street Street { get; set; } = null!;
        public ICollection<Group> Groups { get; set; } = new List<Group>();
        public ICollection<Teacher> Teachers { get; set; } = new List<Teacher>();
    }
}
