using Microsoft.EntityFrameworkCore;
using SchoolEntity.DAL;
using SchoolEntity.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace SchoolEntity.Repositories
{
    internal class GroupRepository
    {
        private readonly SchoolContext _context;
        public GroupRepository(SchoolContext context) => _context = context;

        public Group AddGroup(string name, Guid schoolId)
        {
            var group = new Group { Name = name, SchoolId = schoolId };
            _context.Groups.Add(group);
            _context.SaveChanges();
            return group;
        }

        public List<Group> GetAllGroups()
        {
            return _context.Groups
                .Include(g => g.School)
                .ToList();
        }

        public Group? GetGroupById(Guid id)
        {
            return _context.Groups
                .Include(g => g.School)
                .FirstOrDefault(g => g.Id == id);
        }

        public void UpdateGroup(Guid id, string newName)
        {
            var group = _context.Groups.Find(id);
            if (group != null)
            {
                group.Name = newName;
                _context.SaveChanges();
            }
        }

        public void DeleteGroup(Guid id)
        {
            var group = _context.Groups.Find(id);
            if (group != null)
            {
                _context.Groups.Remove(group);
                _context.SaveChanges();
            }
        }
    }
}
