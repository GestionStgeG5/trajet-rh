using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using TrajetRH.Models;
using Microsoft.IdentityModel.Tokens;

namespace TrajetRH.Services;

public class JwtService
{
    private readonly IConfiguration _config;

    public JwtService(IConfiguration config)
    {
        _config = config;
    }

    public string GenererToken(Utilisateur utilisateur)
    {
        var cle = _config["Jwt:Cle"] ?? "changez-cette-cle-secrete-en-production-svp-32chars";
        var symmetricKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(cle));
        var credentials = new SigningCredentials(symmetricKey, SecurityAlgorithms.HmacSha256);

        var claims = new List<Claim>
        {
            new(ClaimTypes.NameIdentifier, utilisateur.Id.ToString()),
            new(ClaimTypes.Name, utilisateur.NomComplet),
            new(ClaimTypes.Email, utilisateur.Email),
            new(ClaimTypes.Role, utilisateur.Role.ToString())
        };

        var token = new JwtSecurityToken(
            issuer: _config["Jwt:Emetteur"] ?? "TrajetRHApi",
            audience: _config["Jwt:Audience"] ?? "TrajetRHClient",
            claims: claims,
            expires: DateTime.UtcNow.AddHours(8),
            signingCredentials: credentials
        );

        return new JwtSecurityTokenHandler().WriteToken(token);
    }
}
