using Microsoft.EntityFrameworkCore;
using PlantCare.Api.Data;
using PlantCare.Api.DTOs;
using PlantCare.Api.Entities;

namespace PlantCare.Api.Services;

public class DispositivoService
{
    private readonly PlantCareDbContext _context;

    public DispositivoService(PlantCareDbContext context)
    {
        _context = context;
    }

    public async Task<Dispositivo?> BuscarPorDeviceIdAsync(string deviceId)
    {
        return await _context.Dispositivos
            .FirstOrDefaultAsync(d => d.DeviceId == deviceId);
    }

    public async Task<Dispositivo> CadastrarAsync(string deviceId)
    {
        var dispositivo = new Dispositivo
        {
            DeviceId = deviceId.Trim(),
            Status = "PENDENTE",
            DataCadastro = DateTime.UtcNow
        };

        _context.Dispositivos.Add(dispositivo);

        await _context.SaveChangesAsync();

        return dispositivo;
    }

    public async Task<List<Dispositivo>> ListarTodosAsync()
    {
        return await _context.Dispositivos
            .OrderByDescending(d => d.DataCadastro)
            .ToListAsync();
    }

    public async Task<ResultadoVinculoDispositivoDto> VincularAsync(
        string deviceId,
        int usuarioId,
        int plantaMonitoradaId)
    {
        var dispositivo = await _context.Dispositivos
            .FirstOrDefaultAsync(d => d.DeviceId == deviceId);

        if (dispositivo is null)
        {
            return new ResultadoVinculoDispositivoDto
            {
                Sucesso = false,
                Mensagem = "Dispositivo não encontrado."
            };
        }

        var usuario = await _context.Usuarios
            .FirstOrDefaultAsync(u =>
                u.Id == usuarioId &&
                u.Ativo);

        if (usuario is null)
        {
            return new ResultadoVinculoDispositivoDto
            {
                Sucesso = false,
                Mensagem = "Usuário não encontrado ou inativo."
            };
        }

        var planta = await _context.PlantasMonitoradas
            .FirstOrDefaultAsync(p =>
                p.Id == plantaMonitoradaId &&
                p.Ativa);

        if (planta is null)
        {
            return new ResultadoVinculoDispositivoDto
            {
                Sucesso = false,
                Mensagem = "Planta monitorada não encontrada ou inativa."
            };
        }

        if (planta.UsuarioId != usuarioId)
        {
            return new ResultadoVinculoDispositivoDto
            {
                Sucesso = false,
                Mensagem = "A planta monitorada não pertence ao usuário informado."
            };
        }

        var plantaJaPossuiDispositivo = await _context.Dispositivos
            .AnyAsync(d =>
                d.PlantaMonitoradaId == plantaMonitoradaId &&
                d.Id != dispositivo.Id);

        if (plantaJaPossuiDispositivo)
        {
            return new ResultadoVinculoDispositivoDto
            {
                Sucesso = false,
                Mensagem = "Essa planta já possui um dispositivo vinculado."
            };
        }

        dispositivo.UsuarioId = usuarioId;
        dispositivo.PlantaMonitoradaId = plantaMonitoradaId;
        dispositivo.Status = "ATIVO";

        await _context.SaveChangesAsync();

        return new ResultadoVinculoDispositivoDto
        {
            Sucesso = true,
            Mensagem = "Dispositivo vinculado com sucesso.",
            Dispositivo = dispositivo
        };
    }
}