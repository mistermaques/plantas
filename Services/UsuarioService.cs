using Microsoft.EntityFrameworkCore;
using PlantCare.Api.Data;
using PlantCare.Api.DTOs;
using PlantCare.Api.Entities;

namespace PlantCare.Api.Services;

public class UsuarioService
{
    private readonly PlantCareDbContext _context;

    public UsuarioService(PlantCareDbContext context)
    {
        _context = context;
    }

    public async Task<Usuario?> BuscarPorEmailAsync(string email)
    {
        var emailNormalizado = email.Trim().ToLower();

        return await _context.Usuarios
            .FirstOrDefaultAsync(u =>
                u.Email.ToLower() == emailNormalizado);
    }

    public async Task<Usuario?> BuscarPorIdAsync(int id)
    {
        return await _context.Usuarios
            .FirstOrDefaultAsync(u => u.Id == id);
    }

    public async Task<List<Usuario>> ListarTodosAsync()
    {
        return await _context.Usuarios
            .OrderByDescending(u => u.DataCadastro)
            .ToListAsync();
    }

    public async Task<Usuario> CadastrarAsync(
        CadastrarUsuarioDto dto)
    {
        var usuario = new Usuario
        {
            Nome = dto.Nome.Trim(),
            Email = dto.Email.Trim().ToLower(),
            SenhaHash = BCrypt.Net.BCrypt.HashPassword(dto.Senha),
            Ativo = true,
            DataCadastro = DateTime.UtcNow
        };

        _context.Usuarios.Add(usuario);

        await _context.SaveChangesAsync();

        return usuario;
    }
}