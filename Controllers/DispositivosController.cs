using Microsoft.AspNetCore.Mvc;
using PlantCare.Api.DTOs;
using PlantCare.Api.Services;

namespace PlantCare.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class DispositivosController : ControllerBase
{
    private readonly DispositivoService _dispositivoService;

    public DispositivosController(DispositivoService dispositivoService)
    {
        _dispositivoService = dispositivoService;
    }

    [HttpPost]
    public async Task<IActionResult> Cadastrar(
        [FromBody] CadastrarDispositivoDto dto)
    {
        if (string.IsNullOrWhiteSpace(dto.DeviceId))
        {
            return BadRequest(new
            {
                mensagem = "O deviceId é obrigatório."
            });
        }

        var deviceId = dto.DeviceId.Trim();

        var dispositivoExistente =
            await _dispositivoService.BuscarPorDeviceIdAsync(deviceId);

        if (dispositivoExistente is not null)
        {
            return Conflict(new
            {
                mensagem = "Já existe um dispositivo cadastrado com esse deviceId."
            });
        }

        var dispositivo =
            await _dispositivoService.CadastrarAsync(deviceId);

        return CreatedAtAction(
            nameof(BuscarPorDeviceId),
            new { deviceId = dispositivo.DeviceId },
            new
            {
                dispositivo.Id,
                dispositivo.DeviceId,
                dispositivo.Status,
                dispositivo.DataCadastro
            }
        );
    }

    [HttpGet("{deviceId}")]
    public async Task<IActionResult> BuscarPorDeviceId(string deviceId)
    {
        var dispositivo =
            await _dispositivoService.BuscarPorDeviceIdAsync(deviceId);

        if (dispositivo is null)
        {
            return NotFound(new
            {
                mensagem = "Dispositivo não encontrado."
            });
        }

        return Ok(dispositivo);
    }

    [HttpGet]
    public async Task<IActionResult> ListarTodos()
    {
        var dispositivos =
            await _dispositivoService.ListarTodosAsync();

        return Ok(dispositivos);
    }

[HttpPut("{deviceId}/vincular")]
public async Task<IActionResult> Vincular(
    string deviceId,
    [FromBody] VincularDispositivoDto dto)
{
    if (dto.UsuarioId <= 0)
    {
        return BadRequest(new
        {
            mensagem = "O usuarioId é obrigatório."
        });
    }

    if (dto.PlantaMonitoradaId <= 0)
    {
        return BadRequest(new
        {
            mensagem = "O plantaMonitoradaId é obrigatório."
        });
    }

    var resultado = await _dispositivoService.VincularAsync(
        deviceId,
        dto.UsuarioId,
        dto.PlantaMonitoradaId);

    if (!resultado.Sucesso)
    {
        return BadRequest(new
        {
            mensagem = resultado.Mensagem
        });
    }

    var dispositivo = resultado.Dispositivo!;

    return Ok(new
    {
        mensagem = resultado.Mensagem,

        dispositivo = new
        {
            dispositivo.Id,
            dispositivo.DeviceId,
            dispositivo.UsuarioId,
            dispositivo.PlantaMonitoradaId,
            dispositivo.Status
        }
    });
}


}