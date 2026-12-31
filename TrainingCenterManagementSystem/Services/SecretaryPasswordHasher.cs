using System.Globalization;
using System.Security.Cryptography;
using System.Text;

namespace TrainingCenterManagementSystem.Services
{
    internal static class SecretaryPasswordHasher
    {
        private const string FormatVersion = "pbkdf2-sha256";
        private const int Iterations = 600_000;
        private const int SaltSize = 16;
        private const int HashSize = 32;
        private const int MinimumAcceptedIterations = 100_000;
        private const int MaximumAcceptedIterations = 2_000_000;

        public static string HashPassword(string password)
        {
            byte[] salt = RandomNumberGenerator.GetBytes(SaltSize);
            byte[] hash = Rfc2898DeriveBytes.Pbkdf2(
                password,
                salt,
                Iterations,
                HashAlgorithmName.SHA256,
                HashSize);

            return string.Join(
                "$",
                FormatVersion,
                Iterations.ToString(CultureInfo.InvariantCulture),
                Convert.ToBase64String(salt),
                Convert.ToBase64String(hash));
        }

        public static bool VerifyPassword(string storedPassword, string providedPassword, out bool needsRehash)
        {
            needsRehash = false;
            if (storedPassword.StartsWith(FormatVersion + "$", StringComparison.Ordinal))
            {
                string[] parts = storedPassword.Split('$');
                if (parts.Length != 4 ||
                    !int.TryParse(parts[1], NumberStyles.None, CultureInfo.InvariantCulture, out int iterations) ||
                    iterations < MinimumAcceptedIterations ||
                    iterations > MaximumAcceptedIterations)
                {
                    return false;
                }

                byte[] salt;
                byte[] expectedHash;
                try
                {
                    salt = Convert.FromBase64String(parts[2]);
                    expectedHash = Convert.FromBase64String(parts[3]);
                }
                catch (FormatException)
                {
                    return false;
                }

                if (salt.Length != SaltSize || expectedHash.Length != HashSize)
                {
                    return false;
                }

                byte[] actualHash = Rfc2898DeriveBytes.Pbkdf2(
                    providedPassword,
                    salt,
                    iterations,
                    HashAlgorithmName.SHA256,
                    HashSize);
                return CryptographicOperations.FixedTimeEquals(actualHash, expectedHash);
            }

            byte[] legacyPassword = Encoding.UTF8.GetBytes(storedPassword);
            byte[] providedPasswordBytes = Encoding.UTF8.GetBytes(providedPassword);
            bool legacyPasswordMatches = CryptographicOperations.FixedTimeEquals(
                legacyPassword,
                providedPasswordBytes);
            if (legacyPasswordMatches)
            {
                needsRehash = true;
            }

            return legacyPasswordMatches;
        }
    }
}
