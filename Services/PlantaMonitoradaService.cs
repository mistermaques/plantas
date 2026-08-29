using Microsoft.EntityFrameworkCore;
using PlantCare.Api.Data;
using PlantCare.Api.DTOs;
using PlantCare.Api.Entities;

namespace PlantCare.Api.Services;

public class PlantaMonitoradaService
{
    private readonly PlantCareDbContext _context;

    public PlantaMonitoradaService(PlantCareDbContext context)
    {
        _context = context;
    }

    public async Task<Usuario?> BuscarUsuarioAsync(int usuarioId)
    {
        return await _context.Usuarios
            .FirstOrDefaultAsync(u =>
                u.Id == usuarioId &&
                u.Ativo);
    }

    public async Task<PlantaBase?> BuscarPlantaBaseAsync(int plantaBaseId)
    {
        return await _context.PlantasBase
            .FirstOrDefaultAsync(p =>
                p.Id == plantaBaseId &&
                p.Ativo);
    }

    public async Task<PlantaMonitorada> CadastrarAsync(
        CadastrarPlantaMonitoradaDto dto)
    {
        var planta = new PlantaMonitorada
        {
            UsuarioId = dto.UsuarioId,
            PlantaBaseId = dto.PlantaBaseId,
            NomePersonalizado = dto.NomePersonalizado.Trim(),
            Localizacao = dto.Localizacao?.Trim(),
            Observacoes = dto.Observacoes?.Trim(),
            Ativa = true,
            DataCadastro = DateTime.UtcNow
        };

        _context.PlantasMonitoradas.Add(planta);

        await _context.SaveChangesAsync();

        return planta;
    }

    public async Task<PlantaMonitorada?> BuscarPorIdAsync(int id)
    {
        return await _context.PlantasMonitoradas
            .Include(p => p.Usuario)
            .Include(p => p.PlantaBase)
            .FirstOrDefaultAsync(p => p.Id == id);
    }

    public async Task<List<PlantaMonitorada>> ListarTodasAsync()
    {
        return await _context.PlantasMonitoradas
            .Include(p => p.Usuario)
            .Include(p => p.PlantaBase)
            .OrderByDescending(p => p.DataCadastro)
            .ToListAsync();
    }

    public async Task<List<PlantaMonitorada>> ListarPorUsuarioAsync(
        int usuarioId)
    {
        return await _context.PlantasMonitoradas
            .Include(p => p.Usuario)
            .Include(p => p.PlantaBase)
            .Where(p => p.UsuarioId == usuarioId)
            .OrderByDescending(p => p.DataCadastro)
            .ToListAsync();
    }
}