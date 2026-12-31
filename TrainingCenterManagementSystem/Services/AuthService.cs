using System.Linq;
using TrainingCenterManagementSystem.Database;
using TrainingCenterManagementSystem.Models;

namespace TrainingCenterManagementSystem.Services
{
    internal enum UserRole
    {
        None,
        Admin,
        Secretary
    }

    internal class AuthService
    {
        private readonly TrainingCenterDbContext _context;
        private readonly string? _adminUsername;
        private readonly string? _adminPassword;

        public AuthService(TrainingCenterDbContext context, string? adminUsername, string? adminPassword)
        {
            _context = context;
            _adminUsername = adminUsername;
            _adminPassword = adminPassword;
        }

        public UserRole Login(string username, string password)
        {
            if (string.IsNullOrWhiteSpace(username) ||
                string.IsNullOrWhiteSpace(password))
            {
                return UserRole.None;
            }

            if (!string.IsNullOrWhiteSpace(_adminUsername) &&
                !string.IsNullOrWhiteSpace(_adminPassword) &&
                username == _adminUsername && password == _adminPassword)
            {
                return UserRole.Admin;
            }

            Secretary? secretary = _context.Secretaries
                .FirstOrDefault(candidate => candidate.Username == username);
            if (secretary == null ||
                !SecretaryPasswordHasher.VerifyPassword(secretary.Password, password, out bool needsRehash))
            {
                return UserRole.None;
            }

            if (needsRehash)
            {
                secretary.Password = SecretaryPasswordHasher.HashPassword(password);
                _context.SaveChanges();
            }

            return UserRole.Secretary;
        }
    }
}