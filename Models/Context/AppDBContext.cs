using EF_Core.Models;
using Microsoft.EntityFrameworkCore;
using System;

namespace EF_Core.Models.Context
{
    public class AppDbContext : DbContext
    {
        public DbSet<User> Users { get; set; }
        public DbSet<UserProfile> UserProfiles { get; set; }
        public DbSet<Role> Roles { get; set; }
        public DbSet<InterestGroup> InterestGroups { get; set; } 
        public DbSet<UserInterestGroup> UserInterestGroups { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsbuilder)
        {
            optionsbuilder.UseSqlServer(
                "Server=BANBAN\\SQLEXPRESS02;" +
                "Database=EF_Core_DB;" +
                "Trusted_Connection=True;" +
                "Encrypt=True;" +
                "TrustServerCertificate=True;");
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            
            modelBuilder.Entity<Role>().HasData(
                new Role { Id = 1, Title = "Пользователь" },
                new Role { Id = 2, Title = "Менеджер" },
                new Role { Id = 3, Title = "Администратор" }
            );

            
            modelBuilder.Entity<User>().HasData(
                new User
                {
                    Id = 1,
                    Login = "admin",
                    Name = "Администратор",
                    Email = "admin@example.com",
                    Password = "Admin123!",
                    CreatedAt = DateTime.Today,
                    RoleId = 3
                }
            );

            modelBuilder.Entity<InterestGroup>().HasData(
                new InterestGroup { Id = 1, Title = "Программирование", Description = "Группа для программистов" },
                new InterestGroup { Id = 2, Title = "Дизайн", Description = "Группа для дизайнеров" },
                new InterestGroup { Id = 3, Title = "Базы данных", Description = "Группа для администраторов БД" }
            );

            
            modelBuilder.Entity<User>()
                .HasOne(u => u.Profile)
                .WithOne(p => p.User)
                .HasForeignKey<UserProfile>(p => p.UserId)
                .IsRequired(false);

            
            modelBuilder.Entity<Role>()
                .HasMany(r => r.Users)
                .WithOne(u => u.Role)
                .HasForeignKey(u => u.RoleId);

           
            modelBuilder.Entity<User>()
                .Property(u => u.RoleId)
                .HasDefaultValue(1);

            
            modelBuilder.Entity<UserProfile>()
                .Property(p => p.Phone)
                .IsRequired(false);

            modelBuilder.Entity<UserProfile>()
                .Property(p => p.BIO)
                .IsRequired(false);

            modelBuilder.Entity<UserProfile>()
                .Property(p => p.Avaterlurl)
                .IsRequired(false);

           
            modelBuilder.Entity<InterestGroup>()
                .Property(g => g.Title)
                .IsRequired();

            modelBuilder.Entity<InterestGroup>()
                .HasIndex(g => g.Title)
                .IsUnique();

           
            modelBuilder.Entity<UserInterestGroup>()
                .HasKey(uig => new { uig.UserId, uig.InterestGroupId });

         
            modelBuilder.Entity<UserInterestGroup>()
                .HasOne(uig => uig.User)
                .WithMany(u => u.UserInterestGroups)
                .HasForeignKey(uig => uig.UserId)
                .OnDelete(DeleteBehavior.Cascade);

           
            modelBuilder.Entity<UserInterestGroup>()
                .HasOne(uig => uig.InterestGroup)
                .WithMany(g => g.UserInterestGroups)
                .HasForeignKey(uig => uig.InterestGroupId)
                .OnDelete(DeleteBehavior.Cascade);

            
            modelBuilder.Entity<UserInterestGroup>()
                .Property(uig => uig.JoinedAt)
                .IsRequired();
        }
    }
}