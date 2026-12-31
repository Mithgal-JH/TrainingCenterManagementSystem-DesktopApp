using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;
using TrainingCenterManagementSystem.Database;
using TrainingCenterManagementSystem.Models;

namespace TrainingCenterManagementSystem.Services
{
    internal class SecretaryService
    {
        private readonly TrainingCenterDbContext _context;

        public SecretaryService(TrainingCenterDbContext context)
        {
            _context = context;
        }

        public List<Trainee> GetTrainees(string searchText = "")
        {
            return _context.Trainees
                .Where(trainee => string.IsNullOrWhiteSpace(searchText) || trainee.Name.Contains(searchText))
                .OrderBy(trainee => trainee.Name)
                .ToList();
        }

        public Trainee AddTrainee(string name, string address, string phone)
        {
            ValidateTrainee(name, address, phone);

            Trainee trainee = new Trainee();
            trainee.Name = name.Trim();
            trainee.Address = address.Trim();
            trainee.Phone = phone.Trim();

            _context.Trainees.Add(trainee);
            _context.SaveChanges();
            return trainee;
        }

        public void UpdateTrainee(int id, string name, string address, string phone)
        {
            ValidateTrainee(name, address, phone);

            Trainee? trainee = _context.Trainees.Find(id);
            if (trainee == null)
            {
                throw new InvalidOperationException("Trainee not found. Please refresh and try again.");
            }

            trainee.Name = name.Trim();
            trainee.Address = address.Trim();
            trainee.Phone = phone.Trim();
            _context.SaveChanges();
        }

        public void DeleteTrainee(int id)
        {
            Trainee? trainee = _context.Trainees.Find(id);
            if (trainee == null)
            {
                throw new InvalidOperationException("Trainee not found. Please refresh and try again.");
            }

            bool hasRegistrations = _context.Registrations.Any(registration => registration.TraineeId == id);
            bool assignedToGroup = _context.TrainingGroups
                .Any(group => group.Trainees.Any(groupTrainee => groupTrainee.Id == id));

            if (hasRegistrations || assignedToGroup)
            {
                throw new InvalidOperationException(
                    "This trainee has course registrations or group assignments. Remove them before deleting the trainee.");
            }

            _context.Trainees.Remove(trainee);
            _context.SaveChanges();
        }

        public List<Course> GetCourses()
        {
            return _context.Courses
                .OrderBy(course => course.Title)
                .ToList();
        }

        public List<TrainingGroup> GetTrainingGroups(int? courseId = null)
        {
            return _context.TrainingGroups
                .Include(group => group.Course)
                .Where(group => courseId == null || group.CourseId == courseId.Value)
                .OrderBy(group => group.Course.Title)
                .ThenBy(group => group.Time)
                .ToList();
        }

        public TrainingGroup AddTrainingGroup(int courseId, string time, string room)
        {
            ValidateTrainingGroup(courseId, time, room);

            TrainingGroup group = new TrainingGroup();
            group.CourseId = courseId;
            group.Time = time.Trim();
            group.Room = room.Trim();

            _context.TrainingGroups.Add(group);
            _context.SaveChanges();
            return group;
        }

        public void UpdateTrainingGroup(int groupId, int courseId, string time, string room)
        {
            ValidateTrainingGroup(courseId, time, room);

            TrainingGroup? group = _context.TrainingGroups
                .Include(trainingGroup => trainingGroup.Trainees)
                .FirstOrDefault(trainingGroup => trainingGroup.GroupId == groupId);

            if (group == null)
            {
                throw new InvalidOperationException("Training group not found. Please refresh and try again.");
            }

            if (group.CourseId != courseId && group.Trainees.Count > 0)
            {
                throw new InvalidOperationException(
                    "You can't change the course while trainees are assigned to this group.");
            }

            group.CourseId = courseId;
            group.Time = time.Trim();
            group.Room = room.Trim();
            _context.SaveChanges();
        }

        public void DeleteTrainingGroup(int groupId)
        {
            TrainingGroup? group = _context.TrainingGroups
                .Include(trainingGroup => trainingGroup.Trainees)
                .FirstOrDefault(trainingGroup => trainingGroup.GroupId == groupId);

            if (group == null)
            {
                throw new InvalidOperationException("Training group not found. Please refresh and try again.");
            }

            if (group.Trainees.Count > 0)
            {
                throw new InvalidOperationException(
                    "This group still has trainees. Remove them before deleting the group.");
            }

            _context.TrainingGroups.Remove(group);
            _context.SaveChanges();
        }

        public List<Registration> GetRegistrations(int? courseId = null)
        {
            return _context.Registrations
                .Include(registration => registration.Trainee)
                .Include(registration => registration.Course)
                .Where(registration => courseId == null || registration.CourseId == courseId.Value)
                .OrderBy(registration => registration.Course.Title)
                .ThenBy(registration => registration.Trainee.Name)
                .ToList();
        }

        public List<Registration> GetRegistrationsForTrainee(int traineeId)
        {
            return _context.Registrations
                .Include(registration => registration.Course)
                .Where(registration => registration.TraineeId == traineeId)
                .OrderBy(registration => registration.Course.Title)
                .ToList();
        }

        public List<Course> GetCoursesForTrainee(int traineeId)
        {
            return _context.Registrations
                .Where(registration => registration.TraineeId == traineeId)
                .Select(registration => registration.Course)
                .OrderBy(course => course.Title)
                .ToList();
        }

        public List<TrainingGroup> GetTrainingGroupsForTrainee(int traineeId)
        {
            return _context.TrainingGroups
                .Include(group => group.Course)
                .Where(group => group.Trainees.Any(trainee => trainee.Id == traineeId))
                .OrderBy(group => group.Course.Title)
                .ThenBy(group => group.Time)
                .ToList();
        }

        public void RegisterTrainee(int traineeId, int courseId, DateTime registrationDate)
        {
            bool traineeExists = _context.Trainees.Any(trainee => trainee.Id == traineeId);
            bool courseExists = _context.Courses.Any(course => course.CourseId == courseId);

            if (!traineeExists || !courseExists)
            {
                throw new InvalidOperationException("Please choose a valid trainee and course.");
            }

            bool alreadyRegistered = _context.Registrations
                .Any(registration => registration.TraineeId == traineeId && registration.CourseId == courseId);

            if (alreadyRegistered)
            {
                throw new InvalidOperationException("This trainee is already registered for this course.");
            }

            Registration registration = new Registration();
            registration.TraineeId = traineeId;
            registration.CourseId = courseId;
            registration.RegistrationDate = registrationDate;
            registration.Result = null;

            _context.Registrations.Add(registration);
            _context.SaveChanges();
        }

        public List<Trainee> GetUnassignedTrainees(int courseId)
        {
            return _context.Registrations
                .Where(registration => registration.CourseId == courseId &&
                    !_context.TrainingGroups
                        .Where(group => group.CourseId == courseId)
                        .SelectMany(group => group.Trainees)
                        .Any(trainee => trainee.Id == registration.TraineeId))
                .Select(registration => registration.Trainee)
                .OrderBy(trainee => trainee.Name)
                .ToList();
        }

        public List<Trainee> GetAssignedTrainees(int groupId)
        {
            return _context.TrainingGroups
                .Where(group => group.GroupId == groupId)
                .SelectMany(group => group.Trainees)
                .OrderBy(trainee => trainee.Name)
                .ToList();
        }

        public void AssignTraineeToGroup(int traineeId, int groupId)
        {
            TrainingGroup? group = _context.TrainingGroups
                .Include(trainingGroup => trainingGroup.Trainees)
                .FirstOrDefault(trainingGroup => trainingGroup.GroupId == groupId);
            Trainee? trainee = _context.Trainees.Find(traineeId);

            if (group == null || trainee == null)
            {
                throw new InvalidOperationException("Please choose a valid trainee and training group.");
            }

            bool isRegistered = _context.Registrations
                .Any(registration => registration.TraineeId == traineeId && registration.CourseId == group.CourseId);
            if (!isRegistered)
            {
                throw new InvalidOperationException("Only trainees registered for this course can be assigned to a group.");
            }

            bool alreadyAssigned = _context.TrainingGroups
                .Where(trainingGroup => trainingGroup.CourseId == group.CourseId)
                .SelectMany(trainingGroup => trainingGroup.Trainees)
                .Any(groupTrainee => groupTrainee.Id == traineeId);

            if (alreadyAssigned)
            {
                throw new InvalidOperationException("This trainee is already in a group for this course.");
            }

            group.Trainees.Add(trainee);
            _context.SaveChanges();
        }

        public void RemoveTraineeFromGroup(int traineeId, int groupId)
        {
            TrainingGroup? group = _context.TrainingGroups
                .Include(trainingGroup => trainingGroup.Trainees)
                .FirstOrDefault(trainingGroup => trainingGroup.GroupId == groupId);

            if (group == null)
            {
                throw new InvalidOperationException("Training group not found. Please refresh and try again.");
            }

            Trainee? trainee = group.Trainees.FirstOrDefault(groupTrainee => groupTrainee.Id == traineeId);
            if (trainee == null)
            {
                throw new InvalidOperationException("This trainee isn't assigned to the group.");
            }

            group.Trainees.Remove(trainee);
            _context.SaveChanges();
        }

        public List<Payment> GetPaymentsForTrainee(int traineeId, int courseId)
        {
            return _context.Payments
                .Include(payment => payment.Registration)
                    .ThenInclude(registration => registration.Trainee)
                .Include(payment => payment.Registration)
                    .ThenInclude(registration => registration.Course)
                .Where(payment => payment.TraineeId == traineeId && payment.CourseId == courseId)
                .OrderByDescending(payment => payment.PaymentDate)
                .ToList();
        }

        public Registration? GetRegistration(int traineeId, int courseId)
        {
            return _context.Registrations
                .Include(registration => registration.Course)
                .FirstOrDefault(registration =>
                    registration.TraineeId == traineeId && registration.CourseId == courseId);
        }

        public decimal GetTotalPaid(int traineeId, int courseId)
        {
            decimal? totalPaid = _context.Payments
                .Where(payment => payment.TraineeId == traineeId && payment.CourseId == courseId)
                .Sum(payment => (decimal?)payment.Amount);

            if (totalPaid.HasValue)
            {
                return totalPaid.Value;
            }

            return 0m;
        }

        public void AddPayment(int traineeId, int courseId, DateTime paymentDate, decimal amount)
        {
            if (amount <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(amount), "Enter a payment amount greater than zero.");
            }

            Registration? registration = GetRegistration(traineeId, courseId);
            if (registration == null)
            {
                throw new InvalidOperationException("Please choose a valid course registration.");
            }

            decimal totalPaid = GetTotalPaid(traineeId, courseId);
            decimal remainingBalance = registration.Course.Fee - totalPaid;
            if (amount > remainingBalance)
            {
                throw new InvalidOperationException("Payment can't be more than the remaining balance.");
            }

            Payment payment = new Payment();
            payment.Amount = amount;
            payment.PaymentDate = paymentDate;
            payment.TraineeId = traineeId;
            payment.CourseId = courseId;
            payment.Registration = registration;

            _context.Payments.Add(payment);
            _context.SaveChanges();
        }

        private void ValidateTrainingGroup(int courseId, string time, string room)
        {
            if (string.IsNullOrWhiteSpace(time))
            {
                throw new ArgumentException("Please enter a training time.", nameof(time));
            }

            if (string.IsNullOrWhiteSpace(room))
            {
                throw new ArgumentException("Please enter a room.", nameof(room));
            }

            bool courseExists = _context.Courses.Any(course => course.CourseId == courseId);
            if (!courseExists)
            {
                throw new InvalidOperationException("Please choose a valid course for this training group.");
            }
        }

        private static void ValidateTrainee(string name, string address, string phone)
        {
            if (string.IsNullOrWhiteSpace(name))
            {
                throw new ArgumentException("Please enter a trainee name.", nameof(name));
            }

            if (string.IsNullOrWhiteSpace(address))
            {
                throw new ArgumentException("Please enter a trainee address.", nameof(address));
            }

            if (string.IsNullOrWhiteSpace(phone))
            {
                throw new ArgumentException("Please enter a trainee phone number.", nameof(phone));
            }
        }
    }
}
