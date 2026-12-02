using System.Security.Cryptography;
using System.Text;

namespace TraSuaWeb.Helpers
{
    public static class PasswordHelper
    {
        // SHA-256, tra ve chuoi hex thuong 64 ky tu (khop voi script.sql)
        public static string Hash(string input)
        {
            using (var sha = SHA256.Create())
            {
                var bytes = sha.ComputeHash(Encoding.UTF8.GetBytes(input));
                var sb = new StringBuilder();
                foreach (var b in bytes)
                {
                    sb.Append(b.ToString("x2"));
                }
                return sb.ToString();
            }
        }
    }
}
