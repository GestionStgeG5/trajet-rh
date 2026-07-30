using System.Security.Cryptography;

namespace TrajetRH.Services;

public class MotDePasseService
{
    private const int TailleSelOctets = 16;
    private const int TailleHashOctets = 32;
    private const int Iterations = 100_000;

    public (string hash, string sel) Hacher(string motDePasse)
    {
        var sel = RandomNumberGenerator.GetBytes(TailleSelOctets);
        var hash = Rfc2898DeriveBytes.Pbkdf2(motDePasse, sel, Iterations, HashAlgorithmName.SHA256, TailleHashOctets);
        return (Convert.ToBase64String(hash), Convert.ToBase64String(sel));
    }

    public bool Verifier(string motDePasse, string hashAttendu, string selBase64)
    {
        var sel = Convert.FromBase64String(selBase64);
        var hash = Rfc2898DeriveBytes.Pbkdf2(motDePasse, sel, Iterations, HashAlgorithmName.SHA256, TailleHashOctets);
        return CryptographicOperations.FixedTimeEquals(hash, Convert.FromBase64String(hashAttendu));
    }
}
