using System;
using System.Security.Cryptography;

namespace HelpDesk.Helpers
{
    public static class PasswordHasher
    {
        private const int Iterations = 100000;

        public static string Hash(string password)
        {
            var salt = new byte[16];

            using (var rng = RandomNumberGenerator.Create())
            {
                rng.GetBytes(salt);
            }

            using (var pbkdf = new Rfc2898DeriveBytes(password, salt, Iterations))
            {
                return Iterations + ":" + Convert.ToBase64String(salt) + ":" +
                    Convert.ToBase64String(pbkdf.GetBytes(32));
            }
        }

        public static bool Verify(string password, string stored)
        {
            try
            {
                var parts = stored.Split(':');
                int rounds = int.Parse(parts[0]);
                byte[] salt = Convert.FromBase64String(parts[1]);
                byte[] expected = Convert.FromBase64String(parts[2]);

                using (var pbkdf = new Rfc2898DeriveBytes(password, salt, rounds))
                {
                    byte[] actual = pbkdf.GetBytes(expected.Length);
                    int difference = actual.Length ^ expected.Length;

                    for (int i = 0; i < actual.Length; i++)
                    {
                        difference |= actual[i] ^ expected[i];
                    }

                    return difference == 0;
                }
            }
            catch
            {
                return false;
            }
        }
    }
}
