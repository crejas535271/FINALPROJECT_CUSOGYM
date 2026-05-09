using Microsoft.EntityFrameworkCore;
using CUSO_FinalProject.Models;
using System.Data;

namespace CUSO_FinalProject.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<User> Users { get; set; }
        public DbSet<Admin> Admins { get; set; }

        public DbSet<Permission> Permissions { get; set; }
        public DbSet<RolePermission> RolePermissions { get; set; }
        public DbSet<Member> Members { get; set; }
        public DbSet<Contact> Contacts { get; set; }
        public DbSet<Lead> Leads { get; set; }
        public DbSet<Campaign> Campaigns { get; set; }
        public DbSet<Billing> Billings { get; set; }
        public DbSet<Trainer> Trainers { get; set; }
        public DbSet<Announcement> Announcements { get; set; }



        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Configure decimal precision to avoid truncation warnings
            modelBuilder.Entity<Billing>(b =>
            {
                b.Property(x => x.Amount).HasPrecision(18, 2);
                b.Property(x => x.ConvenienceFee).HasPrecision(18, 2);
            });

            modelBuilder.Entity<Lead>(l =>
            {
                l.Property(x => x.Amount).HasPrecision(18, 2);
            });

            // ✅ Seed Permissions
            modelBuilder.Entity<Permission>().HasData(
                new Permission { Id = 1, Name = "ALL" },
                new Permission { Id = 2, Name = "VIEW MEMBERS" },
                new Permission { Id = 3, Name = "MANAGE PROGRAMS" },
                new Permission { Id = 4, Name = "VIEW PROFILE" },
                new Permission { Id = 5, Name = "VIEW PROGRAMS" },
                new Permission { Id = 6, Name = "MANAGE USERS" },
                new Permission { Id = 7, Name = "MANAGE BRANCHES" }
            );
        }
    }
}