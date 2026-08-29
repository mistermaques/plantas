using Microsoft.AspNetCore.Mvc;
using PlantCare.Api.DTOs;
using PlantCare.Api.Services;

namespace PlantCare.Api.Controllers;

[ApiController]
[Route("api/leituras")]
public class LeiturasController : ControllerBase
{
    private readonly LeituraService _service;

    public LeiturasController(LeituraService service)
    {
        _service = service;
    }

    private static LeituraResponseDto Converter(
    Entities.Leitura leitura)
{
    return new LeituraResponseDto
    {
        Id = leitura.Id,

        DeviceId = leitura.Dispositivo.DeviceId,

        Temperatura = leitura.Temperatura,

        UmidadeSolo = leitura.UmidadeSolo,

        ReservatorioComAgua =
            leitura.ReservatorioComAgua,

        StatusTemperatura =
            leitura.StatusTemperatura,

        StatusUmidadeSolo =
            leitura.StatusUmidadeSolo,

        StatusGeral =
            leitura.StatusGeral,

        DataHoraLeitura =
            leitura.DataHoraLeitura,

        DataRecebimento =
            leitura.DataRecebimento
    };
}

    [HttpPost]
    public async Task<IActionResult> Receber(
        [FromBody] ReceberLeituraDto dto)
    {
        if (string.IsNullOrWhiteSpace(dto.DeviceId))
        {
            return BadRequest(new
            {
                mensagem = "O deviceId é obrigatório."
            });
        }

        if (dto.Leituras.UmidadeSolo < 0 ||
            dto.Leituras.UmidadeSolo > 100)
        {
            return BadRequest(new
            {
                mensagem = "A umidade do solo deve estar entre 0 e 100."
            });
        }

        if (dto.DataHora == default)
        {
            return BadRequest(new
            {
                mensagem = "A dataHora da leitura é obrigatória."
            });
        }

        var resultado =
            await _service.ProcessarAsync(dto);

        if (!resultado.Sucesso)
        {
            return BadRequest(new
            {
                mensagem = resultado.Mensagem
            });
        }

        return Ok(resultado);
    }

    [HttpGet("dispositivo/{deviceId}")]
public async Task<IActionResult> ListarPorDispositivo(
    string deviceId)
{
    var leituras =
        await _service.ListarPorDispositivoAsync(deviceId);

    if (leituras.Count == 0)
    {
        return NotFound(new
        {
            mensagem = "Nenhuma leitura encontrada para este dispositivo."
        });
    }

    return Ok(
        leituras.Select(Converter));
}
[HttpGet("dispositivo/{deviceId}/ultima")]
public async Task<IActionResult> BuscarUltima(
    string deviceId)
{
    var leitura =
        await _service.BuscarUltimaPorDispositivoAsync(deviceId);

    if (leitura is null)
    {
        return NotFound(new
        {
            mensagem = "Nenhuma leitura encontrada para este dispositivo."
        });
    }

    return Ok(Converter(leitura));
}


}