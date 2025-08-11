using System.Security.Cryptography;

namespace Bank_Accounts_API_internal.CORE.Service.Security
{

    public static class PasswordHasher
    {
        public static (byte[] hash, byte[] salt) Hash(string password, int iterations = 100_000)
        {
            var salt = RandomNumberGenerator.GetBytes(32);
            using var pbkdf2 = new Rfc2898DeriveBytes(password, salt, iterations, HashAlgorithmName.SHA256);
            return (pbkdf2.GetBytes(64), salt);
        }

        public static bool Verify(string password, byte[] hash, byte[] salt, int iterations = 100_000)
        {
            using var pbkdf2 = new Rfc2898DeriveBytes(password, salt, iterations, HashAlgorithmName.SHA256);
            var computed = pbkdf2.GetBytes(64);
            return CryptographicOperations.FixedTimeEquals(computed, hash);
        }
    }
}
