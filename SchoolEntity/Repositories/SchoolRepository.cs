using Microsoft.EntityFrameworkCore;
using SchoolEntity.DAL;
using SchoolEntity.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace SchoolEntity.Repositories
{
    internal class SchoolRepository
    {
        private readonly SchoolContext _context;
        public SchoolRepository(SchoolContext context) => _context = context;

        public School AddSchool(string name, Guid streetId)
        {
            var school = new School { Name = name, StreetId = streetId };
            _context.Schools.Add(school);
            _context.SaveChanges();
            return school;
        }

        public List<School> GetAllSchools()
        {
            return _context.Schools
                .Include(s => s.Street)
                    .ThenInclude(st => st.Township)
                        .ThenInclude(t => t.City)
                .ToList();
        }

        public School? GetSchoolById(Guid id)
        {
            return _context.Schools
                .Include(s => s.Street)
                    .ThenInclude(st => st.Township)
                        .ThenInclude(t => t.City)
                .FirstOrDefault(s => s.Id == id);
        }

        public void UpdateSchool(Guid id, string newName)
        {
            var school = _context.Schools.Find(id);
            if (school != null)
            {
                school.Name = newName;
                _context.SaveChanges();
            }
        }

        public void DeleteSchool(Guid id)
        {
            var school = _context.Schools.Find(id);
            if (school != null)
            {
                _context.Schools.Remove(school);
                _context.SaveChanges();
            }
        }

    }
}
