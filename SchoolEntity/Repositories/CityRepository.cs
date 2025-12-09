using Microsoft.EntityFrameworkCore;
using SchoolEntity.DAL;
using SchoolEntity.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace SchoolEntity.Repositories
{
    internal class CityRepository
    {
        private readonly SchoolContext _context;
        public CityRepository(SchoolContext context) => _context = context;

        public City AddCity(string name, Guid countryId)
        {
            var city = new City { Name = name, CountryId = countryId };
            _context.Cities.Add(city);
            _context.SaveChanges();
            return city;
        }

        public List<City> GetAllCities()
        {
            return _context.Cities.Include(c => c.Country).ToList();
        }

        public City? GetCityById(Guid id)
        {
            return _context.Cities
                .Include(c => c.Country)
                .FirstOrDefault(c => c.Id == id);
        }

        public void UpdateCity(Guid id, string newName)
        {
            var city = _context.Cities.Find(id);
            if (city != null)
            {
                city.Name = newName;
                _context.SaveChanges();
            }
        }

        public void DeleteCity(Guid id)
        {
            var city = _context.Cities.Find(id);
            if (city != null)
            {
                _context.Cities.Remove(city);
                _context.SaveChanges();
            }
        }
    }
}
