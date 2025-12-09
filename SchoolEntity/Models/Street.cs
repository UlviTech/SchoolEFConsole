using System;
using System.Collections.Generic;
using System.Text;

namespace SchoolEntity.Models
{
    internal class Street
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public string Name { get; set; } = null!;
        public Guid TownshipId { get; set; }
        public Township Township { get; set; } = null!;
        public ICollection<School> Schools { get; set; } = new List<School>();
    }
}
