using System;
using System.Security.Cryptography;
using System.Text;

namespace RitualServices.Services
{
    public static class PasswordHasher
    {
        // Создаёт новую соль и хэш пароля.
        public static void CreateHash(string password, out string hash, out string salt)
        {
            byte[] saltBytes = new byte[16];
            using (var rng = new RNGCryptoServiceProvider())
            {
                rng.GetBytes(saltBytes);
            }
            salt = Convert.ToBase64String(saltBytes);
            hash = ComputeHash(password, salt);
        }

        // Считает SHA-256 от (пароль + соль).
        public static string ComputeHash(string password, string salt)
        {
            using (var sha = SHA256.Create())
            {
                byte[] bytes = Encoding.UTF8.GetBytes(password + salt);
                return Convert.ToBase64String(sha.ComputeHash(bytes));
            }
        }

        // Проверяет пароль по сохранённому хэшу и соли.
        public static bool Verify(string password, string storedHash, string storedSalt)
        {
            return ComputeHash(password, storedSalt) == storedHash;
        }
    }
}