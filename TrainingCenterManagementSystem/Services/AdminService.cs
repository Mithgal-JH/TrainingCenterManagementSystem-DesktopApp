using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;
using TrainingCenterManagementSystem.Database;
using TrainingCenterManagementSystem.Models;

namespace TrainingCenterManagementSystem.Services
{
    internal class AdminService
    {
        private readonly TrainingCenterDbContext _context;

        public AdminService(TrainingCenterDbContext context)
        {
            _context = context;
        }

        public List<Secretary> GetSecretaries(string searchText = "")
        {
            return _context.Secretaries
                .Where(secretary => string.IsNullOrEmpty(searchText) ||
                                    secretary.Name.Contains(searchText))
                .OrderBy(secretary => secretary.Name)
                .ToList();
        }

        public Secretary AddSecretary(string name, string address, string username, string password)
        {
            ValidateSecretary(name, address, username, password, passwordRequired: true);
            username = username.Trim();
            EnsureUsernameIsAvailable(username);

            Secretary secretary = new Secretary
            {
                Name = name.Trim(),
                Address = address.Trim(),
                Username = username,
                Password = SecretaryPasswordHasher.HashPassword(password)
            };

            _context.Secretaries.Add(secretary);
            _context.SaveChanges();
            return secretary;
        }

        public void UpdateSecretary(int id, string name, string address, string username, string password)
        {
            ValidateSecretary(name, address, username, password, passwordRequired: false);

            Secretary? secretary = _context.Secretaries.Find(id);
            if (secretary == null)
            {
                throw new InvalidOperationException("Secretary not found. Please refresh and try again.");
            }

            username = username.Trim();
            EnsureUsernameIsAvailable(username, id);

            secretary.Name = name.Trim();
            secretary.Address = address.Trim();
            secretary.Username = username;
            if (!string.IsNullOrWhiteSpace(password))
            {
                secretary.Password = SecretaryPasswordHasher.HashPassword(password);
            }

            _context.SaveChanges();
        }

        public void DeleteSecretary(int id)
        {
            Secretary? secretary = _context.Secretaries.Find(id);
            if (secretary == null)
            {
                throw new InvalidOperationException("Secretary not found. Please refresh and try again.");
            }

            _context.Secretaries.Remove(secretary);
            _context.SaveChanges();
        }

        public List<Trainer> GetTrainers(string searchText = "")
        {
            return _context.Trainers
                .Where(trainer => string.IsNullOrEmpty(searchText) ||
                                  trainer.Name.Contains(searchText))
                .OrderBy(trainer => trainer.Name)
                .ToList();
        }

        public List<Course> GetTrainerCourses(int trainerId)
        {
            Trainer? trainer = _context.Trainers.Find(trainerId);
            if (trainer == null)
            {
                throw new InvalidOperationException("Trainer not found. Please refresh and try again.");
            }

            _context.Entry(trainer).Collection(selectedTrainer => selectedTrainer.Courses).Load();
            return trainer.Courses.OrderBy(course => course.Title).ToList();
        }

        public Trainer AddTrainer(string name, string address, decimal salary)
        {
            ValidateTrainer(name, address, salary);

            Trainer trainer = new Trainer
            {
                Name = name.Trim(),
                Address = address.Trim(),
                Salary = salary
            };

            _context.Trainers.Add(trainer);
            _context.SaveChanges();
            return trainer;
        }

        public void UpdateTrainer(int id, string name, string address, decimal salary)
        {
            ValidateTrainer(name, address, salary);

            Trainer? trainer = _context.Trainers.Find(id);
            if (trainer == null)
            {
                throw new InvalidOperationException("Trainer not found. Please refresh and try again.");
            }

            trainer.Name = name.Trim();
            trainer.Address = address.Trim();
            trainer.Salary = salary;
            _context.SaveChanges();
        }

        public void DeleteTrainer(int id)
        {
            Trainer? trainer = _context.Trainers.Find(id);
            if (trainer == null)
            {
                throw new InvalidOperationException("Trainer not found. Please refresh and try again.");
            }

            bool hasCourses = _context.Courses.Any(course => course.TrainerId == id);
            if (hasCourses)
            {
                throw new InvalidOperationException("This trainer still has courses. Reassign or remove them before deleting the trainer.");
            }

            _context.Trainers.Remove(trainer);
            _context.SaveChanges();
        }

        public List<Course> GetCourses(string searchText = "")
        {
            return _context.Courses
                .Include(course => course.Trainer)
                .Where(course => string.IsNullOrEmpty(searchText) ||
                                 course.Title.Contains(searchText))
                .OrderBy(course => course.Title)
                .ToList();
        }

        public AdminReportData GetReports()
        {
            List<CourseRegistrationReport> registrationsByCourse = _context.Courses
                .Select(course => new CourseRegistrationReport
                {
                    CourseTitle = course.Title,
                    RegisteredTrainees = course.Registrations.Count
                })
                .OrderByDescending(report => report.RegisteredTrainees)
                .ThenBy(report => report.CourseTitle)
                .ToList();

            List<CoursePaymentReport> paymentsByCourse = _context.Courses
                .Select(course => new CoursePaymentReport
                {
                    CourseTitle = course.Title,
                    TotalPayments = _context.Payments
                        .Where(payment => payment.CourseId == course.CourseId)
                        .Sum(payment => (decimal?)payment.Amount) ?? 0m
                })
                .OrderBy(report => report.CourseTitle)
                .ToList();

            CourseRegistrationReport? highestRegistrationCourse = registrationsByCourse
                .FirstOrDefault(report => report.RegisteredTrainees > 0);

            string? highestRegistrationCourseTitle = null;
            int highestRegistrationTraineeCount = 0;
            if (highestRegistrationCourse != null)
            {
                highestRegistrationCourseTitle = highestRegistrationCourse.CourseTitle;
                highestRegistrationTraineeCount = highestRegistrationCourse.RegisteredTrainees;
            }

            decimal? totalPayments = _context.Payments.Sum(payment => (decimal?)payment.Amount);
            decimal totalPaymentsCollected = 0m;
            if (totalPayments.HasValue)
            {
                totalPaymentsCollected = totalPayments.Value;
            }

            return new AdminReportData
            {
                SecretaryCount = _context.Secretaries.Count(),
                TrainerCount = _context.Trainers.Count(),
                CourseCount = _context.Courses.Count(),
                TraineeCount = _context.Trainees.Count(),
                TrainingGroupCount = _context.TrainingGroups.Count(),
                RegistrationCount = _context.Registrations.Count(),
                TotalPaymentsCollected = totalPaymentsCollected,
                RegistrationsByCourse = registrationsByCourse,
                PaymentsByCourse = paymentsByCourse,
                HighestRegistrationCourseTitle = highestRegistrationCourseTitle,
                HighestRegistrationTraineeCount = highestRegistrationTraineeCount
            };
        }

        public Course AddCourse(string title, string description, decimal fee, int trainerId)
        {
            ValidateCourse(title, description, fee);
            Trainer trainer = GetTrainer(trainerId);

            Course course = new Course
            {
                Title = title.Trim(),
                Description = description.Trim(),
                Fee = fee,
                TrainerId = trainer.Id,
                Trainer = trainer
            };

            _context.Courses.Add(course);
            _context.SaveChanges();
            return course;
        }

        public void UpdateCourse(int id, string title, string description, decimal fee, int trainerId)
        {
            ValidateCourse(title, description, fee);
            Trainer trainer = GetTrainer(trainerId);
            Course? course = _context.Courses.Find(id);
            if (course == null)
            {
                throw new InvalidOperationException("Course not found. Please refresh and try again.");
            }

            course.Title = title.Trim();
            course.Description = description.Trim();
            course.Fee = fee;
            course.TrainerId = trainer.Id;
            course.Trainer = trainer;
            _context.SaveChanges();
        }

        public void DeleteCourse(int id)
        {
            Course? course = _context.Courses.Find(id);
            if (course == null)
            {
                throw new InvalidOperationException("Course not found. Please refresh and try again.");
            }

            bool hasTrainingGroups = _context.TrainingGroups.Any(group => group.CourseId == id);
            bool hasRegistrations = _context.Registrations.Any(registration => registration.CourseId == id);
            if (hasTrainingGroups || hasRegistrations)
            {
                string relatedRecords;
                if (hasTrainingGroups && hasRegistrations)
                {
                    relatedRecords = "training groups and registrations";
                }
                else if (hasTrainingGroups)
                {
                    relatedRecords = "training groups";
                }
                else
                {
                    relatedRecords = "registrations";
                }

                throw new InvalidOperationException(
                    $"This course has {relatedRecords}. Remove or reassign them before deleting the course.");
            }

            _context.Courses.Remove(course);
            _context.SaveChanges();
        }

        private Trainer GetTrainer(int trainerId)
        {
            Trainer? trainer = _context.Trainers.Find(trainerId);
            if (trainer == null)
            {
                throw new InvalidOperationException("Trainer not found. Please choose another one.");
            }

            return trainer;
        }

        private static void ValidateCourse(string title, string description, decimal fee)
        {
            if (string.IsNullOrWhiteSpace(title))
            {
                throw new ArgumentException("Please enter a course title.", nameof(title));
            }

            if (string.IsNullOrWhiteSpace(description))
            {
                throw new ArgumentException("Please enter a course description.", nameof(description));
            }

            if (fee < 0)
            {
                throw new ArgumentOutOfRangeException(nameof(fee), "Course fee must be zero or more.");
            }
        }

        private static void ValidateSecretary(
            string name,
            string address,
            string username,
            string password,
            bool passwordRequired)
        {
            if (string.IsNullOrWhiteSpace(name))
            {
                throw new ArgumentException("Please enter a secretary name.", nameof(name));
            }

            if (string.IsNullOrWhiteSpace(address))
            {
                throw new ArgumentException("Please enter a secretary address.", nameof(address));
            }

            if (string.IsNullOrWhiteSpace(username))
            {
                throw new ArgumentException("Please enter a username.", nameof(username));
            }

            if (passwordRequired && string.IsNullOrWhiteSpace(password))
            {
                throw new ArgumentException("Please enter a password.", nameof(password));
            }
        }

        private static void ValidateTrainer(string name, string address, decimal salary)
        {
            if (string.IsNullOrWhiteSpace(name))
            {
                throw new ArgumentException("Please enter a trainer name.", nameof(name));
            }

            if (string.IsNullOrWhiteSpace(address))
            {
                throw new ArgumentException("Please enter a trainer address.", nameof(address));
            }

            if (salary < 0)
            {
                throw new ArgumentOutOfRangeException(nameof(salary), "Trainer salary must be zero or more.");
            }
        }

        private void EnsureUsernameIsAvailable(string username, int? exceptId = null)
        {
            IQueryable<Secretary> matchingUsernames = _context.Secretaries
                .Where(secretary => secretary.Username == username);

            if (exceptId.HasValue)
            {
                matchingUsernames = matchingUsernames.Where(secretary => secretary.Id != exceptId.Value);
            }

            if (matchingUsernames.Any())
            {
                throw new InvalidOperationException("That username is already in use.");
            }
        }
    }

    internal class AdminReportData
    {
        public int SecretaryCount { get; set; }
        public int TrainerCount { get; set; }
        public int CourseCount { get; set; }
        public int TraineeCount { get; set; }
        public int TrainingGroupCount { get; set; }
        public int RegistrationCount { get; set; }
        public decimal TotalPaymentsCollected { get; set; }
        public List<CourseRegistrationReport> RegistrationsByCourse { get; set; } = new List<CourseRegistrationReport>();
        public List<CoursePaymentReport> PaymentsByCourse { get; set; } = new List<CoursePaymentReport>();
        public string? HighestRegistrationCourseTitle { get; set; }
        public int HighestRegistrationTraineeCount { get; set; }
    }

    internal class CourseRegistrationReport
    {
        public string CourseTitle { get; set; } = string.Empty;
        public int RegisteredTrainees { get; set; }
    }

    internal class CoursePaymentReport
    {
        public string CourseTitle { get; set; } = string.Empty;
        public decimal TotalPayments { get; set; }
    }
}
