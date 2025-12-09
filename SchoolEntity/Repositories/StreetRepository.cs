using Microsoft.EntityFrameworkCore;
using SchoolEntity.DAL;
using SchoolEntity.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace SchoolEntity.Repositories
{
    internal class StreetRepository
    {
        private readonly SchoolContext _context;
        public StreetRepository(SchoolContext context) => _context = context;

        public Street AddStreet(string name, Guid townshipId)
        {
            var street = new Street { Name = name, TownshipId = townshipId };
            _context.Streets.Add(street);
            _context.SaveChanges();
            return street;
        }

        public List<Street> GetAllStreets()
        {
            return _context.Streets.Include(s => s.Township)
                                   .ThenInclude(t => t.City)
                                   .ThenInclude(c => c.Country)
                                   .ToList();
        }

        public Street? GetStreetById(Guid id)
        {
            return _context.Streets
                .Include(s => s.Township)
                    .ThenInclude(t => t.City)
                        .ThenInclude(c => c.Country)
                .FirstOrDefault(s => s.Id == id);
        }

        public void UpdateStreet(Guid id, string newName)
        {
            var street = _context.Streets.Find(id);
            if (street != null)
            {
                street.Name = newName;
                _context.SaveChanges();
            }
        }

        public void DeleteStreet(Guid id)
        {
            var street = _context.Streets.Find(id);
            if (street != null)
            {
                _context.Streets.Remove(street);
                _context.SaveChanges();
            }
        }
    }
}
