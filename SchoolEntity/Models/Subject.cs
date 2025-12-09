using System;
using System.Collections.Generic;
using System.Text;

namespace SchoolEntity.Models
{
    internal class Subject
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public string Name { get; set; } = null!;
        public ICollection<Teacher> Teachers { get; set; } = new List<Teacher>();
        public ICollection<Group> Groups { get; set; } = new List<Group>();
    }
}
