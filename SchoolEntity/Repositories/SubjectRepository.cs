using Microsoft.EntityFrameworkCore;
using SchoolEntity.DAL;
using SchoolEntity.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace SchoolEntity.Repositories
{
    internal class SubjectRepository
    {
        private readonly SchoolContext _context;
        public SubjectRepository(SchoolContext context) => _context = context;

        public Subject AddSubject(string name)
        {
            var subject = new Subject { Name = name };
            _context.Subjects.Add(subject);
            _context.SaveChanges();
            return subject;
        }

        public List<Subject> GetAllSubjects()
        {
            return _context.Subjects
                .Include(s => s.Teachers)
                .Include(s => s.Groups)
                .ToList();
        }

        public Subject? GetSubjectById(Guid id)
        {
            return _context.Subjects
                .Include(s => s.Teachers)
                .Include(s => s.Groups)
                .FirstOrDefault(s => s.Id == id);
        }

        public void UpdateSubject(Guid id, string newName)
        {
            var subject = _context.Subjects.Find(id);
            if (subject != null)
            {
                subject.Name = newName;
                _context.SaveChanges();
            }
        }

        public void DeleteSubject(Guid id)
        {
            var subject = _context.Subjects.Find(id);
            if (subject != null)
            {
                _context.Subjects.Remove(subject);
                _context.SaveChanges();
            }
        }
    }
}
