using Lab_4.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Lab_4.Data
{
    public class LibraryDataContext(DbContextOptions<LibraryDataContext> options) : DbContext(options)
    {
        public DbSet<User> Users { get; set; }

        public DbSet<Author> Authors { get; set; }

        public DbSet<Book> Books { get; set; }

        public DbSet<Category> Categories { get; set; }

        public DbSet<Loan> Loans { get; set; }

        public DbSet<Carousel> Carousels { get; set; }

        public DbSet<Role> Roles { get; set; }

        public DbSet<UserRole> UserRoles { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<UserRole>()
                .HasKey(ur => new { ur.UserId, ur.RoleId });

            modelBuilder.Entity<Role>().HasData(new Role
            {
                RoleId = 1, // ID is required for HasData
                RoleName = "Admin",
                Description = "Administrator with full system access"
            },
                new Role
                {
                    RoleId = 2,
                    RoleName = "Staff",
                    Description = "Library staff who can manage books and loans"
                },
                new Role
                {
                    RoleId = 3,
                    RoleName = "Member",
                    Description = "Standard library member who can borrow books"
                });
        }

    }
}