using System.Security.Cryptography;

namespace RoyalTreatment.Services.Booking;

public static class Codes
{
    // No 0/O, 1/I/L — easy to read out over the phone
    private const string Alphabet = "ABCDEFGHJKMNPQRSTUVWXYZ23456789";

    /// <summary>e.g. RT-7K3QX2 (31^6 ≈ 887 million combinations).</summary>
    public static string NewConfirmationCode()
    {
        Span<char> chars = stackalloc char[6];
        for (var i = 0; i < chars.Length; i++) chars[i] = Alphabet[RandomNumberGenerator.GetInt32(Alphabet.Length)];
        return $"RT-{chars}";
    }

    /// <summary>192-bit random, URL-safe. This is the only thing that authorizes viewing/cancelling a booking.</summary>
    public static string NewManageToken() =>
        Convert.ToBase64String(RandomNumberGenerator.GetBytes(24)).TrimEnd('=').Replace('+', '-').Replace('/', '_');

    public static bool LooksLikeToken(string? token) =>
        token is { Length: 32 } && token.All(c => char.IsAsciiLetterOrDigit(c) || c is '-' or '_');
}
