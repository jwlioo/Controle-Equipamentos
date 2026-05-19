using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Backend.DTOs.Auth;
using Backend.Models;
using Backend.Repositories;
using Microsoft.AspNetCore.Identity;
using Microsoft.IdentityModel.Tokens;

namespace Backend.Services;

public class AuthService : IAuthService
{
    private readonly IUsuarioRepository _repo;
    private readonly IConfiguration _config;
    private readonly PasswordHasher<Usuario> _hasher;

    public AuthService(IUsuarioRepository repo, IConfiguration config)
    {
        _repo = repo;
        _config = config;
        _hasher = new PasswordHasher<Usuario>();
    }

    public async Task<bool> RegisterAsync(RegisterRequest request)
    {
        var existe = await _repo.BuscarPorEmailAsync(request.Email);

        if (existe != null)
            return false;

        var usuario = new Usuario
        {
            Id = Guid.NewGuid(),
            Nome = request.Nome,
            Email = request.Email
        };

        usuario.Senha = _hasher.HashPassword(usuario, request.Senha);

        await _repo.AdicionarAsync(usuario);

        return true;
    }

    public async Task<LoginResponse?> LoginAsync(LoginRequest request)
    {
        var usuario = await _repo.BuscarPorEmailAsync(request.Email);

        if (usuario == null)
            return null;

        var result = _hasher.VerifyHashedPassword(
            usuario,
            usuario.Senha,
            request.Senha
        );

        if (result != PasswordVerificationResult.Success)
            return null;

        var token = GerarToken(usuario);

        return new LoginResponse
        {
            Token = token
        };
    }

    private string GerarToken(Usuario usuario)
    {
        var claims = new[]
        {
            new Claim(ClaimTypes.NameIdentifier, usuario.Id.ToString()),
            new Claim(ClaimTypes.Email, usuario.Email),
            new Claim(ClaimTypes.Name, usuario.Nome)
        };

        var key = new SymmetricSecurityKey(
            Encoding.UTF8.GetBytes(_config["Jwt:Key"]!)
        );

        var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

        var token = new JwtSecurityToken(
            issuer: _config["Jwt:Issuer"],
            audience: _config["Jwt:Audience"],
            claims: claims,
            expires: DateTime.UtcNow.AddHours(2),
            signingCredentials: creds
        );

        return new JwtSecurityTokenHandler().WriteToken(token);
    }
}