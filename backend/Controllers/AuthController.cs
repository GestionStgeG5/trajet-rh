using TrajetRH.Data;
using TrajetRH.DTOs;
using TrajetRH.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace TrajetRH.Controllers;

[ApiController]
[Route("api/auth")]
public class AuthController : ControllerBase
{
    private readonly AppDbContext _db;
    private readonly MotDePasseService _motDePasse;
    private readonly JwtService _jwt;

    public AuthController(AppDbContext db, MotDePasseService motDePasse, JwtService jwt)
    {
        _db = db;
        _motDePasse = motDePasse;
        _jwt = jwt;
    }

    [HttpPost("login")]
    public async Task<ActionResult<LoginResponseDto>> Login(LoginDto dto)
    {
        var utilisateur = await _db.Utilisateurs
            .FirstOrDefaultAsync(u => u.Email.ToLower() == dto.Email.ToLower());

        if (utilisateur is null ||
            !_motDePasse.Verifier(dto.MotDePasse, utilisateur.MotDePasseHash, utilisateur.MotDePasseSel))
        {
            return Unauthorized(new { message = "Email ou mot de passe incorrect." });
        }

        var token = _jwt.GenererToken(utilisateur);

        return Ok(new LoginResponseDto
        {
            Token = token,
            NomComplet = utilisateur.NomComplet,
            Email = utilisateur.Email,
            Role = utilisateur.Role.ToString()
        });
    }
}
