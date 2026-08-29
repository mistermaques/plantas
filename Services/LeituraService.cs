using Microsoft.EntityFrameworkCore;
using PlantCare.Api.Data;
using PlantCare.Api.DTOs;
using PlantCare.Api.Entities;

namespace PlantCare.Api.Services;

public class LeituraService
{
    private readonly PlantCareDbContext _context;

    public LeituraService(PlantCareDbContext context)
    {
        _context = context;
    }

    public async Task<ResultadoLeituraDto> ProcessarAsync(
        ReceberLeituraDto dto)
    {
        // 1. Busca o dispositivo
        var dispositivo = await _context.Dispositivos
            .FirstOrDefaultAsync(d => d.DeviceId == dto.DeviceId);

        if (dispositivo is null)
        {
            return new ResultadoLeituraDto
            {
                Sucesso = false,
                Mensagem = "Dispositivo não encontrado."
            };
        }

        // 2. Verifica se o dispositivo está ativo
        if (dispositivo.Status != "ATIVO")
        {
            return new ResultadoLeituraDto
            {
                Sucesso = false,
                Mensagem = "Dispositivo não está ativo."
            };
        }

        // 3. Verifica se há planta monitorada vinculada
        if (dispositivo.PlantaMonitoradaId is null)
        {
            return new ResultadoLeituraDto
            {
                Sucesso = false,
                Mensagem = "Dispositivo não possui planta monitorada vinculada."
            };
        }

        // 4. Busca a planta monitorada
        var plantaMonitorada = await _context.PlantasMonitoradas
            .FirstOrDefaultAsync(p =>
                p.Id == dispositivo.PlantaMonitoradaId &&
                p.Ativa);

        if (plantaMonitorada is null)
        {
            return new ResultadoLeituraDto
            {
                Sucesso = false,
                Mensagem = "Planta monitorada não encontrada ou inativa."
            };
        }

        // 5. Busca os parâmetros da planta-base
        var plantaBase = await _context.PlantasBase
            .FirstOrDefaultAsync(p =>
                p.Id == plantaMonitorada.PlantaBaseId &&
                p.Ativo);

        if (plantaBase is null)
        {
            return new ResultadoLeituraDto
            {
                Sucesso = false,
                Mensagem = "Planta base não encontrada ou inativa."
            };
        }

        // 6. Classifica temperatura
        var statusTemperatura = ClassificarValor(
            dto.Leituras.Temperatura,
            plantaBase.TemperaturaMinima,
            plantaBase.TemperaturaMaxima);

        // 7. Classifica umidade do solo
        var statusUmidadeSolo = ClassificarValor(
            dto.Leituras.UmidadeSolo,
            plantaBase.UmidadeSoloMinima,
            plantaBase.UmidadeSoloMaxima);

        // 8. Define status geral
        var statusGeral = DefinirStatusGeral(
            statusTemperatura,
            statusUmidadeSolo);

        // 9. Cria a leitura
        var leitura = new Leitura
        {
            DispositivoId = dispositivo.Id,

            Temperatura = dto.Leituras.Temperatura,

            UmidadeSolo = dto.Leituras.UmidadeSolo,

            ReservatorioComAgua =
                dto.Leituras.ReservatorioComAgua,

            StatusTemperatura = statusTemperatura,

            StatusUmidadeSolo = statusUmidadeSolo,

            StatusGeral = statusGeral,

            DataHoraLeitura = dto.DataHora,

            DataRecebimento = DateTime.UtcNow
        };

        // 10. Salva a leitura
        _context.Leituras.Add(leitura);

        // 11. Atualiza última comunicação
        dispositivo.UltimaComunicacao = DateTime.UtcNow;

        await _context.SaveChangesAsync();

        return new ResultadoLeituraDto
        {
            Sucesso = true,
            Mensagem = "Leitura recebida e processada com sucesso.",

            StatusTemperatura = statusTemperatura,
            StatusUmidadeSolo = statusUmidadeSolo,
            StatusGeral = statusGeral,

            LeituraId = leitura.Id
        };
    }

    private static string ClassificarValor(
        decimal valor,
        decimal minimo,
        decimal maximo)
    {
        if (valor >= minimo && valor <= maximo)
        {
            return "NORMAL";
        }

        var toleranciaInferior = minimo * 0.10m;
        var toleranciaSuperior = maximo * 0.10m;

        if (
            valor >= minimo - toleranciaInferior &&
            valor <= maximo + toleranciaSuperior
        )
        {
            return "ATENCAO";
        }

        return "CRITICO";
    }

    private static string DefinirStatusGeral(
        string statusTemperatura,
        string statusUmidadeSolo)
    {
        if (
            statusTemperatura == "CRITICO" ||
            statusUmidadeSolo == "CRITICO"
        )
        {
            return "CRITICO";
        }

        if (
            statusTemperatura == "ATENCAO" ||
            statusUmidadeSolo == "ATENCAO"
        )
        {
            return "ATENCAO";
        }

        return "NORMAL";
    }



public async Task<List<Leitura>> ListarPorDispositivoAsync(
    string deviceId)
{
    return await _context.Leituras
        .Include(l => l.Dispositivo)
        .Where(l => l.Dispositivo.DeviceId == deviceId)
        .OrderByDescending(l => l.DataHoraLeitura)
        .ToListAsync();
}

public async Task<Leitura?> BuscarUltimaPorDispositivoAsync(
    string deviceId)
{
    return await _context.Leituras
        .Include(l => l.Dispositivo)
        .Where(l => l.Dispositivo.DeviceId == deviceId)
        .OrderByDescending(l => l.DataHoraLeitura)
        .FirstOrDefaultAsync();
}








}