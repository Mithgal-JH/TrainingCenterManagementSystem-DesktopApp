using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using TrainingCenterManagementSystem.Models;
namespace TrainingCenterManagementSystem.Database
{
    internal class TrainingCenterDbContext : DbContext
    {
        private readonly string? _connectionString;

        public TrainingCenterDbContext()
        {
        }

        public TrainingCenterDbContext(string connectionString)
        {
            _connectionString = connectionString;
        }

        public DbSet<User> Users { get; set; }
        public DbSet<Course> Courses { get; set; }
        public DbSet<Payment> Payments { get; set; }

        public DbSet<Trainee> Trainees { get; set; }

        public DbSet<Trainer> Trainers { get; set; }
        public DbSet<Secretary> Secretaries { get; set; }
        public DbSet<TrainingGroup> TrainingGroups { get; set; }
        public DbSet<Registration> Registrations { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (optionsBuilder.IsConfigured)
            {
                return;
            }

            string? connectionString = _connectionString;
            if (string.IsNullOrWhiteSpace(connectionString))
            {
                IConfiguration configuration = new ConfigurationBuilder()
                    .AddUserSecrets(typeof(Program).Assembly, optional: true)
                    .AddEnvironmentVariables()
                    .Build();
                connectionString = configuration.GetConnectionString("TrainingCenter");
            }

            if (string.IsNullOrWhiteSpace(connectionString))
            {
                throw new InvalidOperationException(
                    "Configure ConnectionStrings:TrainingCenter using .NET User Secrets or an environment variable.");
            }

            optionsBuilder.UseSqlServer(connectionString);
        }


        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<User>()
                .UseTptMappingStrategy();

            modelBuilder.Entity<User>()
                .ToTable("Users");

            modelBuilder.Entity<Trainee>()
                .ToTable("Trainees");

            modelBuilder.Entity<Trainer>()
                .ToTable("Trainers");

            modelBuilder.Entity<Secretary>()
                .ToTable("Secretaries");

            // User Inheritance
            modelBuilder.Entity<User>()
                .HasKey(u => u.Id);

            // Trainer - Course (One To Many)
            modelBuilder.Entity<Course>()
                .HasOne(c => c.Trainer)
                .WithMany(t => t.Courses)
                .HasForeignKey(c => c.TrainerId);

            // Course - TrainingGroup (One To Many)
            modelBuilder.Entity<TrainingGroup>()
                .HasKey(g => g.GroupId);

            modelBuilder.Entity<TrainingGroup>()
                .HasOne(g => g.Course)
                .WithMany(c => c.TrainingGroups)
                .HasForeignKey(g => g.CourseId);

            // Trainee - Course through Registration
            modelBuilder.Entity<Registration>()
                .HasKey(r => new { r.TraineeId, r.CourseId });

            modelBuilder.Entity<Registration>()
                .HasOne(r => r.Trainee)
                .WithMany(t => t.Registrations)
                .HasForeignKey(r => r.TraineeId)
                .OnDelete(DeleteBehavior.NoAction);

            modelBuilder.Entity<Registration>()
                .HasOne(r => r.Course)
                .WithMany(c => c.Registrations)
                .HasForeignKey(r => r.CourseId)
                .OnDelete(DeleteBehavior.NoAction);

            // Registration - Payment (One To Many)
            modelBuilder.Entity<Payment>()
                .HasOne(p => p.Registration)
                .WithMany(r => r.Payments)
                .HasForeignKey(p => new { p.TraineeId, p.CourseId })
                .OnDelete(DeleteBehavior.NoAction);

            // Trainee - TrainingGroup (Many To Many)
            modelBuilder.Entity<Trainee>()
                .HasMany(t => t.TrainingGroups)
                .WithMany(g => g.Trainees)
                .UsingEntity<Dictionary<string, object>>(
                    "TraineeTrainingGroup",
                    right => right
                        .HasOne<TrainingGroup>()
                        .WithMany()
                        .HasForeignKey("TrainingGroupsGroupId")
                        .OnDelete(DeleteBehavior.NoAction),
                    left => left
                        .HasOne<Trainee>()
                        .WithMany()
                        .HasForeignKey("TraineesId")
                        .OnDelete(DeleteBehavior.NoAction),
                    join =>
                    {
                        join.HasKey("TraineesId", "TrainingGroupsGroupId");
                    });
        }


    }
}
