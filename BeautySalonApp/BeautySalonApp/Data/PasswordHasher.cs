using System;
using System.Security.Cryptography;
using System.Text;
namespace BeautySalonApp.Data;
public static class PasswordHasher
{
    public static string GenerateSalt()
    {
        byte[] saltBytes = new byte[16];
        using (var provider = RandomNumberGenerator.Create())
        {
            provider.GetBytes(saltBytes);
        }
        return Convert.ToBase64String(saltBytes);
    }
    public static string ComputeHash(string password, string salt)
    {
        using (SHA256 sha256 = SHA256.Create())
        {
            string combined = salt + password;
            byte[] bytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(combined));
            StringBuilder builder = new StringBuilder();
            foreach (byte b in bytes)
            {
                builder.Append(b.ToString("X2"));
            }
            return builder.ToString();
        }
    }
}
