using System.Security.Cryptography;
using System.Text;

namespace ExaLearn.Web.Services;

public static class PinHasher
{
    public static string Hash(string pin)
    {
        var bytes = SHA256.HashData(Encoding.UTF8.GetBytes($"ExaLearn-PIN::{pin.Trim()}"));
        return Convert.ToHexString(bytes);
    }

    public static bool Verify(string pin, string storedHash) =>
        string.Equals(Hash(pin), storedHash, StringComparison.OrdinalIgnoreCase);

    public static string FormatPounds(int points) => $"£{(points / 100m):0.00}";
}
