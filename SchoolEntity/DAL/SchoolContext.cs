using Microsoft.EntityFrameworkCore;
using SchoolEntity.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace SchoolEntity.DAL
{
    internal class SchoolContext : DbContext
    {

        public DbSet<Country> Countries { get; set; } = null!;
        public DbSet<City> Cities { get; set; } = null!;
        public DbSet<Township> Townships { get; set; } = null!;
        public DbSet<Street> Streets { get; set; } = null!;
        public DbSet<School> Schools { get; set; } = null!;
        public DbSet<Group> Groups { get; set; } = null!;
        public DbSet<Teacher> Teachers { get; set; } = null!;
        public DbSet<Student> Students { get; set; } = null!;
        public DbSet<Subject> Subjects { get; set; } = null!;


        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer(
         "Server=ULVI\\SQLEXPRESS;Database=SchoolDb;Trusted_Connection=True;TrustServerCertificate=True;");
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Country>().HasMany(c => c.Cities).WithOne(c => c.Country).HasForeignKey(c => c.CountryId).OnDelete(DeleteBehavior.Restrict);
            modelBuilder.Entity<City>().HasMany(c => c.Townships).WithOne(t => t.City).HasForeignKey(t => t.CityId).OnDelete(DeleteBehavior.Restrict);
            modelBuilder.Entity<Township>().HasMany(t => t.Streets).WithOne(s => s.Township).HasForeignKey(s => s.TownshipId).OnDelete(DeleteBehavior.Restrict);
            modelBuilder.Entity<Street>().HasMany(s => s.Schools).WithOne(s => s.Street).HasForeignKey(s => s.StreetId).OnDelete(DeleteBehavior.Restrict);
            modelBuilder.Entity<School>().HasMany(s => s.Groups).WithOne(g => g.School).HasForeignKey(g => g.SchoolId).OnDelete(DeleteBehavior.Restrict);
            modelBuilder.Entity<School>().HasMany(s => s.Teachers).WithOne(t => t.School).HasForeignKey(t => t.SchoolId).OnDelete(DeleteBehavior.Restrict);
            modelBuilder.Entity<Group>().HasMany(g => g.Students).WithOne(s => s.Group).HasForeignKey(s => s.GroupId).OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Group>()
                .HasMany(g => g.Teachers)
                .WithMany(t => t.Groups)
                .UsingEntity<Dictionary<string, object>>(
                    "GroupTeacher",
                    j => j.HasOne<Teacher>().WithMany().HasForeignKey("TeacherId").OnDelete(DeleteBehavior.Restrict),
                    j => j.HasOne<Group>().WithMany().HasForeignKey("GroupId").OnDelete(DeleteBehavior.Restrict)
                );

            modelBuilder.Entity<Teacher>()
                .HasMany(t => t.Subjects)
                .WithMany(s => s.Teachers)
                .UsingEntity<Dictionary<string, object>>(
                    "TeacherSubject",
                    j => j.HasOne<Subject>().WithMany().HasForeignKey("SubjectId").OnDelete(DeleteBehavior.Restrict),
                    j => j.HasOne<Teacher>().WithMany().HasForeignKey("TeacherId").OnDelete(DeleteBehavior.Restrict)
                );

            modelBuilder.Entity<Group>()
                .HasMany(g => g.Subjects)
                .WithMany(s => s.Groups)
                .UsingEntity<Dictionary<string, object>>(
                    "GroupSubject",
                    j => j.HasOne<Subject>().WithMany().HasForeignKey("SubjectId").OnDelete(DeleteBehavior.Restrict),
                    j => j.HasOne<Group>().WithMany().HasForeignKey("GroupId").OnDelete(DeleteBehavior.Restrict)
                );
        }
    }
}
