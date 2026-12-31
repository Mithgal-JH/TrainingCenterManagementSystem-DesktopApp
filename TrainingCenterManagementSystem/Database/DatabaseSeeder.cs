
using System;
using System.Linq;
using TrainingCenterManagementSystem.Models;
using TrainingCenterManagementSystem.Services;

namespace TrainingCenterManagementSystem.Database
{
    internal static class DatabaseSeeder
    {
        public static void Seed(
            TrainingCenterDbContext context,
            string? secretaryUsername,
            string? secretaryPassword)
        {
            bool hasSecretaryUsername = !string.IsNullOrWhiteSpace(secretaryUsername);
            bool hasSecretaryPassword = !string.IsNullOrWhiteSpace(secretaryPassword);
            if (hasSecretaryUsername != hasSecretaryPassword)
            {
                throw new InvalidOperationException(
                    "Configure both InitialSecretary:Username and InitialSecretary:Password, or leave both unset.");
            }

            // Prevent inserting duplicate sample data.
            if (context.Users.Any())
            {
                if (hasSecretaryUsername)
                {
                    SeedSecretary(context, secretaryUsername!.Trim(), secretaryPassword!);
                }

                return;
            }

            // 1. Add Trainer
            Trainer trainer = new Trainer
            {
                Name = "Sample Trainer",
                Address = "Training Center",
                Salary = 800
            };

            context.Trainers.Add(trainer);
            context.SaveChanges();

            // 2. Add Trainee
            Trainee trainee = new Trainee
            {
                Name = "Sample Trainee",
                Address = "Training Center",
                Phone = "0000000000"
            };

            context.Trainees.Add(trainee);
            context.SaveChanges();

            // 3. Add Course
            Course course = new Course
            {
                Title = "C# Programming",
                Description = "Introduction to C# and OOP",
                Fee = 300,
                TrainerId = trainer.Id,
                Trainer = trainer
            };

            context.Courses.Add(course);
            context.SaveChanges();

            // 5. Add Training Group
            TrainingGroup group = new TrainingGroup
            {
                Room = "Lab 1",
                Time = "10:00 AM",
                CourseId = course.CourseId,
                Course = course
            };

            context.TrainingGroups.Add(group);
            context.SaveChanges();

            // 6. Add Registration
            Registration registration = new Registration
            {
                TraineeId = trainee.Id,
                CourseId = course.CourseId,
                Trainee = trainee,
                Course = course,
                RegistrationDate = DateTime.Today
            };

            context.Registrations.Add(registration);
            context.SaveChanges();

            // 7. Add Payment
            Payment payment = new Payment
            {
                Amount = 150,
                PaymentDate = DateTime.Today,
                TraineeId = trainee.Id,
                CourseId = course.CourseId,
                Registration = registration
            };

            context.Payments.Add(payment);
            context.SaveChanges();

            if (hasSecretaryUsername)
            {
                SeedSecretary(context, secretaryUsername!.Trim(), secretaryPassword!);
            }
        }

        private static void SeedSecretary(TrainingCenterDbContext context, string username, string password)
        {
            if (context.Secretaries.Any(secretary => secretary.Username == username))
            {
                return;
            }

            Secretary secretary = new Secretary
            {
                Name = "Sample Secretary",
                Address = "Training Center",
                Username = username,
                Password = SecretaryPasswordHasher.HashPassword(password)
            };

            context.Secretaries.Add(secretary);
            context.SaveChanges();
        }
    }
}
