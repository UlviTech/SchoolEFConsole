using Microsoft.EntityFrameworkCore;
using SchoolEntity.DAL;
using SchoolEntity.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace SchoolEntity.Repositories
{
    internal class StudentRepository
    {
        private readonly SchoolContext _context;
        public StudentRepository(SchoolContext context) => _context = context;

        public Student AddStudent(string name, Guid groupId)
        {
            var student = new Student { Name = name, GroupId = groupId };
            _context.Students.Add(student);
            _context.SaveChanges();
            return student;
        }

        public List<Student> GetAllStudents()
        {
            return _context.Students
                .Include(s => s.Group)
                    .ThenInclude(g => g.School)
                .ToList();
        }

        public Student? GetStudentById(Guid id)
        {
            return _context.Students
                .Include(s => s.Group)
                    .ThenInclude(g => g.School)
                .FirstOrDefault(s => s.Id == id);
        }

        public void UpdateStudent(Guid id, string newName)
        {
            var student = _context.Students.Find(id);
            if (student != null)
            {
                student.Name = newName;
                _context.SaveChanges();
            }
        }

        public void DeleteStudent(Guid id)
        {
            var student = _context.Students.Find(id);
            if (student != null)
            {
                _context.Students.Remove(student);
                _context.SaveChanges();
            }
        }
    }
}
