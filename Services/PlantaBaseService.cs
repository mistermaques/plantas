using Microsoft.EntityFrameworkCore;
using PlantCare.Api.Data;
using PlantCare.Api.DTOs;
using PlantCare.Api.Entities;

namespace PlantCare.Api.Services;

public class PlantaBaseService
{
    private readonly PlantCareDbContext _context;

    public PlantaBaseService(PlantCareDbContext context)
    {
        _context = context;
    }

    public async Task<List<PlantaBase>> ListarTodasAsync()
    {
        return await _context.PlantasBase
            .OrderBy(p => p.NomePopular)
            .ToListAsync();
    }

    public async Task<PlantaBase?> BuscarPorIdAsync(int id)
    {
        return await _context.PlantasBase
            .FirstOrDefaultAsync(p => p.Id == id);
    }

    public async Task<PlantaBase?> BuscarPorNomeAsync(string nome)
    {
        return await _context.PlantasBase
            .FirstOrDefaultAsync(p =>
                p.NomePopular.ToLower() == nome.Trim().ToLower());
    }

    public async Task<PlantaBase> CadastrarAsync(CadastrarPlantaBaseDto dto)
    {
        var planta = new PlantaBase
        {
            NomePopular = dto.NomePopular.Trim(),

            TemperaturaMinima = dto.TemperaturaMinima,
            TemperaturaMaxima = dto.TemperaturaMaxima,

            UmidadeSoloMinima = dto.UmidadeSoloMinima,
            UmidadeSoloMaxima = dto.UmidadeSoloMaxima,

            IntervaloIrrigacaoHoras = dto.IntervaloIrrigacaoHoras,

            Descricao = dto.Descricao,

            CuidadosAdicionais = dto.CuidadosAdicionais,

            Observacoes = dto.Observacoes,

            Ativo = true,

            DataCadastro = DateTime.UtcNow
        };

        _context.PlantasBase.Add(planta);

        await _context.SaveChangesAsync();

        return planta;
    }
}