using System;
using System.Collections.Generic;
using System.Text;

namespace SchoolEntity.Models
{
    internal class Teacher
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public string Name { get; set; } = null!;
        public Guid SchoolId { get; set; }
        public School School { get; set; } = null!;
        public ICollection<Group> Groups { get; set; } = new List<Group>();
        public ICollection<Subject> Subjects { get; set; } = new List<Subject>();
    }
}
