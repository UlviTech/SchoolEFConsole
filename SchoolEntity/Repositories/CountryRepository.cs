using SchoolEntity.DAL;
using SchoolEntity.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace SchoolEntity.Repositories
{
    internal class CountryRepository
    {
        private readonly SchoolContext _context;

        public CountryRepository(SchoolContext context)
        {
            _context = context;
        }

        public Country AddCountry(string name)
        {
            var country = new Country { Name = name };
            _context.Countries.Add(country);
            _context.SaveChanges();
            return country;
        }

        public List<Country> GetAllCountries()
        {
            return _context.Countries.ToList();
        }

        public Country? GetCountryById(Guid id)
        {
            return _context.Countries.Find(id);
        }

        public void UpdateCountry(Guid id, string newName)
        {
            var country = _context.Countries.Find(id);
            if (country != null)
            {
                country.Name = newName;
                _context.SaveChanges();
            }
        }

        public void DeleteCountry(Guid id)
        {
            var country = _context.Countries.Find(id);
            if (country != null)
            {
                _context.Countries.Remove(country);
                _context.SaveChanges();
            }
        }
    }
}
