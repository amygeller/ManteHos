using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Security.Cryptography;

namespace ManteHos.Security
{
    public static class PasswordHelper
    {
        /// <summary>
        /// Hashes a password using SHA256 and returns a Base64 encoded string.
        /// </summary>
        public static string Hash(string password)
        {
            if (password == null)
                throw new ArgumentNullException(nameof(password));

            var bytes = Encoding.UTF8.GetBytes(password);
            var enteredHash = Convert.ToBase64String(SHA256.Create().ComputeHash(bytes));
            return enteredHash;
        }
    }
}