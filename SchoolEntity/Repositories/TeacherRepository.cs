using Microsoft.EntityFrameworkCore;
using SchoolEntity.DAL;
using SchoolEntity.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace SchoolEntity.Repositories
{
    internal class TeacherRepository
    {
        private readonly SchoolContext _context;
        public TeacherRepository(SchoolContext context) => _context = context;


        public Teacher AddTeacher(string name, Guid schoolId)
        {
            var teacher = new Teacher { Name = name, SchoolId = schoolId };
            _context.Teachers.Add(teacher);
            _context.SaveChanges();
            return teacher;
        }

        public List<Teacher> GetAllTeachers()
        {
            return _context.Teachers
                .Include(t => t.School)
                .Include(t => t.Groups)
                .Include(t => t.Subjects)
                .ToList();
        }

        public Teacher? GetTeacherById(Guid id)
        {
            return _context.Teachers
                .Include(t => t.School)
                .Include(t => t.Groups)
                .Include(t => t.Subjects)
                .FirstOrDefault(t => t.Id == id);
        }

        public void UpdateTeacher(Guid id, string newName)
        {
            var teacher = _context.Teachers.Find(id);
            if (teacher != null)
            {
                teacher.Name = newName;
                _context.SaveChanges();
            }
        }

        public void DeleteTeacher(Guid id)
        {
            var teacher = _context.Teachers.Find(id);
            if (teacher != null)
            {
                _context.Teachers.Remove(teacher);
                _context.SaveChanges();
            }
        }
    }
}
