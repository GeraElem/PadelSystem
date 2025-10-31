using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace BusinessLogic
{
    public class Utiles
    {
        public static string Sha512(string hashpassword, string salt)
        {
            string saltAndPwd = String.Concat(hashpassword, salt);
            var bytes = System.Text.Encoding.UTF8.GetBytes(saltAndPwd);
            using var hash = System.Security.Cryptography.SHA512.Create();
            var hashedInputBytes = hash.ComputeHash(bytes);
            var hashedInputStringBuilder = new System.Text.StringBuilder(128);
            foreach (var b in hashedInputBytes)
            {
                hashedInputStringBuilder.Append(b.ToString("X2"));
            }

            return hashedInputStringBuilder.ToString();
        }

        public static string RandomNumbers(int length)
        {
            const string valid = "1234567890";
            StringBuilder res = new StringBuilder();
            using RNGCryptoServiceProvider rng = new RNGCryptoServiceProvider();
            byte[] uintBuffer = new byte[sizeof(uint)];

            while (length-- > 0)
            {
                rng.GetBytes(uintBuffer);
                uint num = BitConverter.ToUInt32(uintBuffer, 0);
                res.Append(valid[(int)(num % (uint)valid.Length)]);
            }

            return res.ToString();
        }
    }
}
