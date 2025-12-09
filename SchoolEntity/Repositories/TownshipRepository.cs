using Microsoft.EntityFrameworkCore;
using SchoolEntity.DAL;
using SchoolEntity.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace SchoolEntity.Repositories
{
    internal class TownshipRepository
    {
        private readonly SchoolContext _context;
        public TownshipRepository(SchoolContext context) => _context = context;

        public Township AddTownship(string name, Guid cityId)
        {
            var township = new Township { Name = name, CityId = cityId };
            _context.Townships.Add(township);
            _context.SaveChanges();
            return township;
        }

        public List<Township> GetAllTownships()
        {
            return _context.Townships.Include(t => t.City).ThenInclude(c => c.Country).ToList();
        }

        public Township? GetTownshipById(Guid id)
        {
            return _context.Townships
                .Include(t => t.City)
                    .ThenInclude(c => c.Country)
                .FirstOrDefault(t => t.Id == id);
        }

        public void UpdateTownship(Guid id, string newName)
        {
            var township = _context.Townships.Find(id);
            if (township != null)
            {
                township.Name = newName;
                _context.SaveChanges();
            }
        }

        public void DeleteTownship(Guid id)
        {
            var township = _context.Townships.Find(id);
            if (township != null)
            {
                _context.Townships.Remove(township);
                _context.SaveChanges();
            }
        }
    }
}
