using System.Security.Cryptography;
using System.Text;

namespace Электронная_система_центра_ремонта_компьютерной_техники;

public static class PasswordHasher
{
    public static string Hash(string password)
    {
        var bytes = SHA256.HashData(Encoding.UTF8.GetBytes(password));
        return Convert.ToHexString(bytes);
    }
}
