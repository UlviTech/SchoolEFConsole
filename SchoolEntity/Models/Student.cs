using System;
using System.Collections.Generic;
using System.Text;

namespace SchoolEntity.Models
{
    internal class Student
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public string Name { get; set; } = null!;

        public Guid GroupId { get; set; }
        public Group Group { get; set; } = null!;
    }
}
